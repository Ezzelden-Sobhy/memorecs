using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Charts;
using Application.ViewModels.Invoices;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Invoice;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class InvoiceItemService : ServiceBase<InvoiceItem>, IInvoiceItemService
{
    private readonly IMapper _mapper;
    private readonly UnitOfWork _UoW;


    public InvoiceItemService(IMapper mapper, UnitOfWork uoW)
    {
        _mapper = mapper;
        _UoW = uoW;
    }


    public async Task<bool> AddAsync(InvoiceItemVM invoiceItemVm)
    {
        try
        {
            var productPrice = await _UoW.ProductPriceRepository.GetByIdAsync(invoiceItemVm.ProductPriceId);
            if (productPrice != null)
            {
                invoiceItemVm.UnitPrice = productPrice.Price ?? 0;
                invoiceItemVm.TotalPrice = (productPrice.Price > 0 ? invoiceItemVm.Quantity * productPrice.Price : 0) ?? 0;
                var invoiceItem = _mapper.Map<InvoiceItem>(invoiceItemVm);
                invoiceItem.Available = invoiceItemVm.Quantity;
                await _UoW.InvoiceItemRepository.AddAsync(invoiceItem);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    var invoice = await _UoW.InvoiceRepository.GetByIdAsync(invoiceItemVm.InvoiceId);
                    if (invoice != null)
                    {
                        invoice.SubTotal += invoiceItem.TotalPrice;
                        var total = invoice.SubTotal - invoice.Discount;
                        invoice.Total = total > 0 ? total : 0;
                        _UoW.InvoiceRepository.Update(invoice);
                        await _UoW.SaveChangesAsync(isTransaction: false);
                    }
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
        }
        catch (Exception ex)
        {
        }
        PushLog(Message(CommandResultType.CreationFailed));

        return (false);
    }

    public async Task<bool> UpdateAcceptedAndDamaged(PrepareInvoiceItemAcceptAndDamageVM invoiceItemVm)
    {
        try
        {
            var invoiceItem = await _UoW.InvoiceItemRepository.GetByIdAsync(invoiceItemVm.Id);
            if (invoiceItem != null)
            {
                invoiceItem.Accepted = invoiceItemVm.Accepted ?? 0;
                invoiceItem.Available = invoiceItemVm.Accepted ?? 0;
                invoiceItem.Damaged = invoiceItemVm.Damaged ?? 0;
                var returned = (invoiceItem.Quantity - invoiceItemVm.Accepted) ?? 0;
                invoiceItem.TotalPrice = (returned * invoiceItem.UnitPrice);
                _UoW.InvoiceItemRepository.Update(invoiceItem);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {

                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
        }
        catch (Exception ex)
        {
        }
        PushLog(Message(CommandResultType.UpdateFailed));

        return (false);

    }

    public async Task<(bool, int, int)> RemoveAsync(int id, string currentUserId)
    {
        try
        {
            var invoiceItem = await _UoW.InvoiceItemRepository.GetByIdAsync(id);
            if (invoiceItem != null)
            {
                invoiceItem.Deleted = true;
                invoiceItem.UpdatedById = currentUserId;
                invoiceItem.UpdatedOnUtc = Extantion.AddUtcTime();
                _UoW.InvoiceItemRepository.Update(invoiceItem);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    var invoice = await _UoW.InvoiceRepository.GetByIdAsync(invoiceItem.InvoiceId);
                    if (invoice != null)
                    {
                        var subTotal = invoice.SubTotal - invoiceItem.TotalPrice;
                        invoice.SubTotal = subTotal > 0 ? subTotal : 0;
                        var total = invoice.SubTotal > 0 ? invoice.SubTotal - invoice.Discount : 0;
                        invoice.Total = total;
                        _UoW.InvoiceRepository.Update(invoice);
                        await _UoW.SaveChangesAsync(isTransaction: false);
                    }
                    PushLog(Message(CommandResultType.DeleteSuccess));
                    return (true, invoiceItem.WarehouseItemId, invoiceItem.Quantity);
                }
            }
        }
        catch (Exception ex)
        {
        }
        PushLog(Message(CommandResultType.DeleteFailed));

        return (false, 0, 0);


    }

    public async Task<InvoiceItemVM?> GetInvoiceItemAsync(int id, bool hidden = false)
    {
        return await _UoW.InvoiceItemRepository.GetFirstProjectionAsync<InvoiceItemVM>(config: _mapper.ConfigurationProvider,
            predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
    }


    public async Task<JqueryDataTablesPagedResults<InvoiceItemDatatableVM>> GetWarehouseItemsListDataTableAsync(JqueryDataTablesParameters table, int id)
    {
        try
        {
            var q = table.Search.Value;
            var items = await _UoW.InvoiceItemRepository
                .GetDataTableProjectionAsync<InvoiceItemDatatableVM>(
                    query: query => query
                        .Where(e =>
                            e.InvoiceId == id &&
                            (
                                string.IsNullOrWhiteSpace(q) ||
                                e.Quantity.ToString().Contains(q) ||
                                e.TotalPrice.ToString().Contains(q) ||
                                e.UnitPrice.ToString().Contains(q) ||
                                e.ProductName.ToString().Contains(q)
                            )
                        )
                    , table: table
                    , config: _mapper.ConfigurationProvider
                );
            return items;
        }
        catch (Exception e)
        {
        }
        return null;

    }

    public async Task<IEnumerable<InvoiceItemForUpdateQuantities>> GetInvoiceItemForUpdateQuantitiesAsync(List<int> invoiceItemsIds)
    {
        var result = Enumerable.Empty<InvoiceItemForUpdateQuantities>();

        try
        {

            result = await _UoW.InvoiceItemRepository.GetQuery(WriteContext: true)
              .Where(c => invoiceItemsIds.Contains(c.Id))
              .Include(c => c.InvoiceItemWithRecords.Where(s => !s.Deleted))
              .ThenInclude(c => c.Record)
              .Select(c => new InvoiceItemForUpdateQuantities
              {
                  InvoiceItemId = c.Id,
                  WarehouseItemId = c.WarehouseItemId,
                  InvoiceItemWithRecords = c.InvoiceItemWithRecords,
              })
              .ToListAsync();

        }
        catch (Exception ex)
        {
        }
        return result;
    }


    public async Task<List<DonutChart<int>>> GetProductInOrders(DateTime startDate, DateTime endDate)
    {
        var result = new List<DonutChart<int>>();
        try
        {

            result = await _UoW.InvoiceItemRepository
            .GetQuery()
            .AsNoTracking()
            .Where(c => c.Invoice.InvoiceStep == InvoiceStep.Completed && c.Invoice.CreatedOnUtc.Date >= startDate.Date && c.Invoice.CreatedOnUtc.Date <= endDate.Date)
            .Include(c => c.ProductPrice)
            .Include(c => c.ProductPrice.Product)
            .GroupBy(c => c.ProductPrice.ProductId).Select(c => new DonutChart<int>
            {
                Label = c.Select(e => e.ProductPrice.Product.EnName).FirstOrDefault(),
                Values = c.Select(e => e.InvoiceId).Distinct().Count(),
            }).ToListAsync();
        }
        catch (Exception ex)
        {
        }
        return result;
    }
}