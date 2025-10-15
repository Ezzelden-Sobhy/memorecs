using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Data.Context;
using Data.UnitOfWork;
using Domain.Models.Constants;
using Domain.Models.Warehouse;
using Domain.Models.Warehouse.WarehouseItem;
using Domain.Models.WarehouseProductGenerateQRCodeRequest;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class ManageStockService : ServiceBase<WarehouseItem>, IManageStockService
{
    private readonly UnitOfWork _UoW;
    private readonly WriteDbContext _writeDbContext;

    public ManageStockService(UnitOfWork uoW, WriteDbContext writeDbContext)
    {
        _UoW = uoW;
        _writeDbContext = writeDbContext;
    }


    public async Task UpdateQrCodeWarehouseItemByStatus(RequestStatus status, int id)
    {
        try
        {
            var item = await _writeDbContext.WarehouseProductGenerateQRCodeRequest
                .Include(e => e.Warehouse)
                .Include(e => e.WarehouseItem)
                .Include(e => e.WarehouseItem.Product)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (item != null)
            {
                UpdateRequests(item, status);
                if (status == RequestStatus.Approved)
                {
                    if (item.Warehouse != null)
                    {
                        item.Warehouse.Quantity += item.Quantity;
                        item.Warehouse.Available += item.Quantity;
                    }

                    if (item.WarehouseItem != null)
                    {
                        item.WarehouseItem.Quantity += item.Quantity;
                        item.WarehouseItem.Available += item.Quantity;
                        if (item.WarehouseItem.Product != null)
                        {
                            item.WarehouseItem.Product.Quantity += item.Quantity;
                            item.WarehouseItem.Product.Available += item.Quantity;
                        }
                    }
                }
                if (await _writeDbContext.SaveChangesAsync() > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                }
            }
        }
        catch (Exception ex)
        {

        }
        PushLog(Message(CommandResultType.UpdateFailed));


    }


    public async Task UpdateReservedWarehouseItemByStatus(RequestStatus status, int id, int quantity)
    {
        try
        {
            var item = await _writeDbContext.WarehouseItem
                .Include(e => e.Warehouse)
                .Include(e => e.Product)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (item != null)
            {
                if (status == RequestStatus.Approved)
                {
                    if (item.Warehouse != null)
                    {
                        item.Warehouse.Available -= quantity;
                        item.Warehouse.Reserved += quantity;
                    }
                    item.Available -= quantity;
                    item.Reserved += quantity;

                    if (item.Product != null)
                    {
                        item.Product.Available -= quantity;
                        item.Product.Reserved += quantity;
                    }
                }
                else if (status == RequestStatus.Canceled)
                {
                    if (item.Warehouse != null)
                    {
                        item.Warehouse.Available += quantity;
                        item.Warehouse.Reserved -= quantity;
                    }

                    item.Available += quantity;
                    item.Reserved -= quantity;
                    if (item.Product != null)
                    {
                        item.Product.Available += quantity;
                        item.Product.Reserved -= quantity;
                    }
                }
                if (await _writeDbContext.SaveChangesAsync() > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                }
            }
        }
        catch (Exception ex)
        {
        }
        PushLog(Message(CommandResultType.UpdateFailed));

    }

    public async Task UpdateSoldWarehouseItem(int invoiceId)
    {

        var invoiceInfo = await _writeDbContext.Invoice
            .Where(e => e.Id == invoiceId)
            .Include(e => e.Items.Where(d => !d.Deleted))
            .AsNoTracking()
            .FirstOrDefaultAsync();
        if (invoiceInfo is { Items: not null } && invoiceInfo.Items.Any())
        {
            var WarehouseItemIds = invoiceInfo.Items.Select(e => e.WarehouseItemId).ToList();
            if (WarehouseItemIds is { Count: > 0 })
            {
                var WarehouseItems = await _writeDbContext.WarehouseItem
                    .Include(e => e.Product)
                    .Include(e => e.Warehouse)
                    .Where(e => WarehouseItemIds.Contains(e.Id))
                    .ToListAsync();

                if (WarehouseItems?.Count > 0)
                {
                    WarehouseItems.ForEach(wItem =>
                    {
                        var invoiceItemQuantity = invoiceInfo.Items.Where(s => s.WarehouseItemId == wItem.Id).Sum(e => e.Quantity);
                        wItem.Reserved -= (invoiceItemQuantity > 0 ? invoiceItemQuantity : 0);
                        wItem.Quantity -= (invoiceItemQuantity > 0 ? invoiceItemQuantity : 0);
                        wItem.Sold += (invoiceItemQuantity > 0 ? invoiceItemQuantity : 0);
                        if (wItem.Warehouse != null)
                        {
                            wItem.Warehouse.Reserved -= (invoiceItemQuantity > 0 ? invoiceItemQuantity : 0);
                            wItem.Warehouse.Quantity -= (invoiceItemQuantity > 0 ? invoiceItemQuantity : 0);
                            wItem.Warehouse.Sold += (invoiceItemQuantity > 0 ? invoiceItemQuantity : 0);
                        }
                        if (wItem.Product != null)
                        {
                            wItem.Product.Reserved -= (invoiceItemQuantity > 0 ? invoiceItemQuantity : 0);
                            wItem.Product.Quantity -= (invoiceItemQuantity > 0 ? invoiceItemQuantity : 0);
                            wItem.Product.Sold += (invoiceItemQuantity > 0 ? invoiceItemQuantity : 0);
                        }
                    });
                    _writeDbContext.UpdateRange(WarehouseItems);
                    if (await _writeDbContext.SaveChangesAsync() > 0)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                    }
                }

            }

        }
    }

    public async Task<bool> AllowedItem(int WarehouseItemId, int quantity)
    {
        return await _writeDbContext.WarehouseItem
            .Include(e => e.Warehouse)
            .Include(e => e.Product)
            .AnyAsync(e => e.Id == WarehouseItemId && e.Available >= quantity && !e.NotAvailable);
    }





    #region Helpers

    // Encapsulate the logic for updating requests based on status
    void UpdateRequests(WarehouseProductGenerateQRCodeRequest item, RequestStatus status)
    {
        switch (status)
        {
            case RequestStatus.Pending:
                IncrementRequests(item.Warehouse, item.WarehouseItem);
                break;
            case RequestStatus.Approved:
                DecrementPendingRequests(item.Warehouse, item.WarehouseItem);
                IncrementApprovedRequests(item.Warehouse, item.WarehouseItem);
                break;
            case RequestStatus.Canceled:
                DecrementPendingRequests(item.Warehouse, item.WarehouseItem);
                IncrementCanceledRequests(item.Warehouse, item.WarehouseItem);
                break;
        }
    }

    void IncrementRequests(Warehouse warehouse, WarehouseItem warehouseItem)
    {
        if (warehouse != null)
        {
            warehouse.Requests += 1;
            warehouse.PendingRequests += 1;
        }
        if (warehouseItem != null)
        {
            warehouseItem.Requests += 1;
            warehouseItem.PendingRequests += 1;
        }
    }

    void DecrementPendingRequests(Warehouse warehouse, WarehouseItem warehouseItem)
    {
        if (warehouse != null)
        {
            warehouse.PendingRequests -= 1;
        }
        if (warehouseItem != null)
        {
            warehouseItem.PendingRequests -= 1;
        }
    }

    void IncrementApprovedRequests(Warehouse warehouse, WarehouseItem warehouseItem)
    {
        if (warehouse != null)
        {
            warehouse.ApprovedRequests += 1;
        }
        if (warehouseItem != null)
        {
            warehouseItem.ApprovedRequests += 1;
        }
    }

    void IncrementCanceledRequests(Warehouse warehouse, WarehouseItem warehouseItem)
    {
        if (warehouse != null)
        {
            warehouse.CanceledRequests += 1;
        }
        if (warehouseItem != null)
        {
            warehouseItem.CanceledRequests += 1;
        }
    }


    #endregion
}