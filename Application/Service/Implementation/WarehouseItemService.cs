using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Invoices;
using Application.ViewModels.Warehouse.WarehouseItem;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Invoice;
using Domain.Models.Warehouse.WarehouseItem;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class WarehouseItemService : ServiceBase<WarehouseItem>, IWarehouseItemService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public WarehouseItemService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        public async Task<bool> AddAsync(WarehouseItemVM warehouseItemVm)
        {
            try
            {
                var WarehouseItem = _mapper.Map<WarehouseItem>(warehouseItemVm);
                await _UoW.WarehouseItemRepository.AddAsync(WarehouseItem);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.CreationFailed));

            return false;

        }


        public async Task<bool> UpdateAsync(WarehouseItemVM warehouseItemVm)
        {

            try
            {
                var WarehouseItem = await _UoW.WarehouseItemRepository.GetByIdAsync(warehouseItemVm.Id);
                if (WarehouseItem != null)
                {
                    WarehouseItem.ProductId = warehouseItemVm.ProductId;
                    WarehouseItem.Message = warehouseItemVm.Message;
                    WarehouseItem.NotAvailable = warehouseItemVm.NotAvailable;
                    WarehouseItem.DisplayOrder = warehouseItemVm.DisplayOrder;
                    WarehouseItem.Hidden = warehouseItemVm.Hidden;
                    WarehouseItem.UpdatedById = warehouseItemVm.UpdatedById;
                    WarehouseItem.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.WarehouseItemRepository.Update(WarehouseItem);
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

            return false;
        }
        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var city = await _UoW.WarehouseItemRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    _UoW.WarehouseItemRepository.Update(city);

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
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.WarehouseItemRepository.Any(e => e.Id == id && e.Hidden != true);
        }


        public async Task<IEnumerable<WarehouseItemVM>?> GetWarehouseItemVmAsync(string language, bool hidden = false)
        {
            return await _UoW.WarehouseItemRepository.GetProjectionAsync<WarehouseItemVM>(config: _mapper.ConfigurationProvider, language: language,
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<JqueryDataTablesPagedResults<WarehouseItemDatatable>> GetWarehouseItemsListDataTableAsync(JqueryDataTablesParameters table, int id)
        {
            try
            {
                var q = table.Search.Value;
                return await _UoW.WarehouseItemRepository
                    .GetDataTableProjectionAsync<WarehouseItemDatatable>(
                        query: query => query
                            .Where(e =>
                            e.WarehouseId == id &&
                             e.Warehouse != null &&
                             e.Available > 0 &&
                            !e.Warehouse.Hidden &&
                            e.Product != null &&
                            !e.NotAvailable &&
                            !e.Hidden &&
                            !e.Product.Hidden &&
                                (
                                e.Product.ArName.ToLower().Contains(q) ||
                                e.Product.EnName.ToLower().Contains(q) ||
                                e.Product.ArDescription.ToLower().Contains(q) ||
                                e.Product.EnDescription.ToLower().Contains(q)
                                )
                        )
                        , table: table
                        , config: _mapper.ConfigurationProvider
                    );
            }
            catch (Exception e)
            {
            }
            return null;
        }

        public async Task<WarehouseItemVM?> GetWarehouseItemAsync(int id, bool hidden = false)
        {
            return await _UoW.WarehouseItemRepository.GetFirstProjectionAsync<WarehouseItemVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }

        public async Task<int> GetCountAsync(bool hidden = false)
        {
            return await _UoW.WarehouseItemRepository.GetQuery().CountAsync(e => hidden == false || e.Hidden != hidden);
        }


        public async Task<IEnumerable<WarehouseItemVM>> GetAllAsync(int WarehouseId, bool hidden = false)
        {
            return await _UoW.WarehouseItemRepository.GetProjectionAsync<WarehouseItemVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => e.WarehouseId == WarehouseId && (hidden == false || e.Hidden != hidden));
        }


        public async Task<IEnumerable<WarehouseItemVM>> GetListOfProductsAsync(int WarehouseId)
        {
            return await _UoW.WarehouseItemRepository.GetProjectionAsync<WarehouseItemVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => e.WarehouseId == WarehouseId && !e.NotAvailable && !e.Hidden);
        }

        public async Task<IEnumerable<WarehouseItem>> GetAllAsync(IEnumerable<int> ids)
        {
            return await _UoW.WarehouseItemRepository.GetQuery(WriteContext: true)
                .Where(c => ids.Contains(c.Id) && !c.Deleted && !c.Hidden)
                .Include(c => c.Warehouse)
                .Include(c => c.Product)
                .ToListAsync();

        }

        public void UpdateWarehouseItemsBalance(Invoice invoice, IEnumerable<WarehouseItem> WarehouseItems, IEnumerable<InvoiceItemForUpdateQuantities>? invoiceItemForUpdateQuantities = null, IEnumerable<ModifiedInvoiceExcelVM>? invoiceItemForUpdatedExcelQuantities = null)
        {
            switch (invoice.InvoiceStatus)
            {
                case InvoiceStatus.ReturnDamaged:

                    UpdateQuantitiesInDamagedCase(invoice, WarehouseItems);
                    break;

                case InvoiceStatus.ReturnUnwanted:
                    UpdateQuantitiesInUnwantedCase(invoice, WarehouseItems);

                    break;

                case InvoiceStatus.ReturnPartiallyDamaged:
                    UpdateQuantitiesInPartiallyDamagedCase(invoice, WarehouseItems, invoiceItemForUpdateQuantities);

                    break;

                case InvoiceStatus.ReturnPartiallyAccepted:
                    UpdateQuantitiesInPartiallyAcceptedCase(invoice, WarehouseItems, invoiceItemForUpdateQuantities);

                    break;

                case InvoiceStatus.ReturnPartiallyDamagedAndAccepted:
                    UpdateQuantitiesInPartiallyDamagedAndAcceptedCase(invoice, WarehouseItems, invoiceItemForUpdateQuantities);

                    break;

                default:
                    break;
            }

        }

        private static void UpdateQuantitiesInUnwantedCase(Invoice invoice, IEnumerable<WarehouseItem> WarehouseItems)
        {
            if (invoice.Items?.Count > 0)
            {
                foreach (var item in invoice.Items)
                {
                    var warehouseItem = WarehouseItems.FirstOrDefault(c => c.Id == item.WarehouseItemId);
                    if (warehouseItem is not null)
                    {
                        var invoiceItemQuantity = item.Available;

                        warehouseItem.Available += invoiceItemQuantity;
                        warehouseItem.Quantity += invoiceItemQuantity;
                        warehouseItem.Sold -= invoiceItemQuantity;
                        if (warehouseItem.Warehouse != null)
                        {
                            warehouseItem.Warehouse.Available += invoiceItemQuantity;
                            warehouseItem.Warehouse.Quantity += invoiceItemQuantity;
                            warehouseItem.Warehouse.Sold -= invoiceItemQuantity;
                        }
                        if (warehouseItem.Product != null)
                        {
                            warehouseItem.Product.Available += invoiceItemQuantity;
                            warehouseItem.Product.Quantity += invoiceItemQuantity;
                            warehouseItem.Product.Sold -= invoiceItemQuantity;
                        }
                        item.Accepted += invoiceItemQuantity;
                        item.Available = item.Quantity - (item.Accepted + item.Damaged);
                    }
                }
            }

        }

        private static int? SetUnWantedQuantities(WarehouseItem warehouseItem, int? invoiceItemQuantity)
        {
            if (invoiceItemQuantity <= 0)
                invoiceItemQuantity = 0;

            warehouseItem.Available += invoiceItemQuantity.Value;
            warehouseItem.Quantity += invoiceItemQuantity.Value;
            warehouseItem.Sold -= invoiceItemQuantity.Value;
            if (warehouseItem.Warehouse != null)
            {
                warehouseItem.Warehouse.Available += invoiceItemQuantity.Value;
                warehouseItem.Warehouse.Quantity += invoiceItemQuantity.Value;
                warehouseItem.Warehouse.Sold -= invoiceItemQuantity.Value;
            }
            if (warehouseItem.Product != null)
            {
                warehouseItem.Product.Available += invoiceItemQuantity.Value;
                warehouseItem.Product.Quantity += invoiceItemQuantity.Value;
                warehouseItem.Product.Sold -= invoiceItemQuantity.Value;
            }

            return invoiceItemQuantity;
        }

        private static void UpdateQuantitiesInDamagedCase(Invoice invoice, IEnumerable<WarehouseItem> WarehouseItems)
        {
            if (invoice.Items?.Count > 0)
            {
                foreach (var item in invoice.Items)
                {
                    var warehouseItem = WarehouseItems.FirstOrDefault(c => c.Id == item.WarehouseItemId);
                    if (warehouseItem is not null)
                    {
                        var invoiceItemQuantity = item.Available;

                        warehouseItem.Damaged += invoiceItemQuantity;
                        warehouseItem.Quantity += invoiceItemQuantity;
                        warehouseItem.Sold -= invoiceItemQuantity;
                        if (warehouseItem.Warehouse != null)
                        {
                            warehouseItem.Warehouse.Damaged += invoiceItemQuantity;
                            warehouseItem.Warehouse.Quantity += invoiceItemQuantity;
                            warehouseItem.Warehouse.Sold -= invoiceItemQuantity;
                        }
                        if (warehouseItem.Product != null)
                        {
                            warehouseItem.Product.Damaged += invoiceItemQuantity;
                            warehouseItem.Product.Quantity += invoiceItemQuantity;
                            warehouseItem.Product.Sold -= invoiceItemQuantity;
                        }
                        item.Damaged += invoiceItemQuantity;
                        item.Available = item.Quantity - (item.Accepted + item.Damaged);
                    }
                }
            }
        }

        private static void SetDamagedQuantites(WarehouseItem wItem, int? invoiceItemQuantity)
        {
            wItem.Damaged += SetQuantity(invoiceItemQuantity);
            wItem.Quantity += SetQuantity(invoiceItemQuantity);
            wItem.Sold -= SetQuantity(invoiceItemQuantity);
            if (wItem.Warehouse != null)
            {
                wItem.Warehouse.Damaged += SetQuantity(invoiceItemQuantity);
                wItem.Warehouse.Quantity += SetQuantity(invoiceItemQuantity);
                wItem.Warehouse.Sold -= SetQuantity(invoiceItemQuantity);
            }
            if (wItem.Product != null)
            {
                wItem.Product.Damaged += SetQuantity(invoiceItemQuantity);
                wItem.Product.Quantity += SetQuantity(invoiceItemQuantity);
                wItem.Product.Sold -= SetQuantity(invoiceItemQuantity);
            }
        }

        private static void UpdateQuantitiesInPartiallyAcceptedCase(Invoice invoice, IEnumerable<WarehouseItem> WarehouseItems, IEnumerable<InvoiceItemForUpdateQuantities>? invoiceItemForUpdateQuantities)
        {
            if (invoiceItemForUpdateQuantities is not null && invoiceItemForUpdateQuantities.Any())
            {
                foreach (var invoiceItemForUpdateQuantity in invoiceItemForUpdateQuantities)
                {
                    var warehouseItem = WarehouseItems.FirstOrDefault(c => c.Id == invoiceItemForUpdateQuantity.WarehouseItemId);
                    if (warehouseItem is not null)
                    {
                        var returnedItemsQuantity = invoiceItemForUpdateQuantity.ReturnedQty;

                        if (returnedItemsQuantity <= 0)
                            returnedItemsQuantity = 0;

                        warehouseItem.Available += returnedItemsQuantity;
                        warehouseItem.Quantity += returnedItemsQuantity;
                        warehouseItem.Sold -= returnedItemsQuantity;
                        if (warehouseItem.Warehouse != null)
                        {
                            warehouseItem.Warehouse.Available += returnedItemsQuantity;
                            warehouseItem.Warehouse.Quantity += returnedItemsQuantity;
                            warehouseItem.Warehouse.Sold -= returnedItemsQuantity;
                        }
                        if (warehouseItem.Product != null)
                        {
                            warehouseItem.Product.Available += returnedItemsQuantity;
                            warehouseItem.Product.Quantity += returnedItemsQuantity;
                            warehouseItem.Product.Sold -= returnedItemsQuantity;
                        }
                        var invoiceItem = invoice?.Items?.FirstOrDefault(s => s.Id == invoiceItemForUpdateQuantity.InvoiceItemId);
                        if (invoiceItem != null)
                        {
                            invoiceItem.Accepted += returnedItemsQuantity;
                            invoiceItem.Available = invoiceItem.Quantity - (invoiceItem.Accepted + invoiceItem.Damaged);
                        }

                    }
                }
            }
        }
        private static void UpdateQuantitiesInPartiallyDamagedAndAcceptedCase(Invoice invoice, IEnumerable<WarehouseItem> WarehouseItems, IEnumerable<InvoiceItemForUpdateQuantities>? invoiceItemForUpdateQuantities)
        {
            if (invoiceItemForUpdateQuantities is not null && invoiceItemForUpdateQuantities.Any())
            {
                foreach (var invoiceItemForUpdateQuantity in invoiceItemForUpdateQuantities)
                {
                    var warehouseItem = WarehouseItems.FirstOrDefault(c => c.Id == invoiceItemForUpdateQuantity.WarehouseItemId);
                    if (warehouseItem is not null)
                    {
                        int returnedQty = invoiceItemForUpdateQuantity.ReturnedQty;
                        int damagedQty = invoiceItemForUpdateQuantity.DamagedQty;
                        if (returnedQty <= 0)
                            returnedQty = 0;

                        if (damagedQty <= 0)
                            damagedQty = 0;

                        int retrivedQuantity = returnedQty + damagedQty;

                        warehouseItem.Available += returnedQty;
                        warehouseItem.Damaged += damagedQty;
                        warehouseItem.Quantity += retrivedQuantity;


                        warehouseItem.Sold -= retrivedQuantity;
                        if (warehouseItem.Warehouse != null)
                        {
                            warehouseItem.Warehouse.Available += returnedQty;
                            warehouseItem.Warehouse.Damaged += damagedQty;
                            warehouseItem.Warehouse.Quantity += retrivedQuantity;
                            warehouseItem.Warehouse.Sold -= retrivedQuantity;
                        }
                        if (warehouseItem.Product != null)
                        {
                            warehouseItem.Product.Available += returnedQty;
                            warehouseItem.Product.Damaged += damagedQty;
                            warehouseItem.Product.Quantity += retrivedQuantity;
                            warehouseItem.Product.Sold -= retrivedQuantity;
                        }
                        var invoiceItem = invoice?.Items?.FirstOrDefault(s => s.Id == invoiceItemForUpdateQuantity.InvoiceItemId);
                        if (invoiceItem != null)
                        {
                            invoiceItem.Accepted += returnedQty;
                            invoiceItem.Damaged += damagedQty;
                            invoiceItem.Available = invoiceItem.Quantity - (invoiceItem.Accepted + invoiceItem.Damaged);
                        }


                    }
                }
            }
        }
        private static void UpdateQuantitiesInPartiallyDamagedCase(Invoice invoice, IEnumerable<WarehouseItem> WarehouseItems, IEnumerable<InvoiceItemForUpdateQuantities>? invoiceItemForUpdateQuantities)
        {
            if (invoiceItemForUpdateQuantities is not null && invoiceItemForUpdateQuantities.Any())
            {
                foreach (var invoiceItemForUpdateQuantity in invoiceItemForUpdateQuantities)
                {
                    var warehouseItem = WarehouseItems.FirstOrDefault(c => c.Id == invoiceItemForUpdateQuantity.WarehouseItemId);
                    if (warehouseItem is not null)
                    {
                        int returnedQty = invoiceItemForUpdateQuantity.ReturnedQty;
                        int damagedQty = invoiceItemForUpdateQuantity.DamagedQty;
                        if (returnedQty <= 0)
                            returnedQty = 0;

                        if (damagedQty <= 0)
                            damagedQty = 0;

                        int retrivedQuantity = returnedQty + damagedQty;

                        warehouseItem.Available += returnedQty;
                        warehouseItem.Damaged += damagedQty;
                        warehouseItem.Quantity += retrivedQuantity;
                        warehouseItem.Sold -= retrivedQuantity;

                        if (warehouseItem.Warehouse != null)
                        {
                            warehouseItem.Warehouse.Available += returnedQty;
                            warehouseItem.Warehouse.Damaged += damagedQty;
                            warehouseItem.Warehouse.Quantity += retrivedQuantity;
                            warehouseItem.Warehouse.Sold -= retrivedQuantity;
                        }
                        if (warehouseItem.Product != null)
                        {
                            warehouseItem.Product.Available += returnedQty;
                            warehouseItem.Product.Damaged += damagedQty;
                            warehouseItem.Product.Quantity += retrivedQuantity;
                            warehouseItem.Product.Sold -= retrivedQuantity;
                        }
                        var invoiceItem = invoice?.Items?.FirstOrDefault(s => s.Id == invoiceItemForUpdateQuantity.InvoiceItemId);
                        if (invoiceItem != null)
                        {
                            invoiceItem.Accepted += returnedQty;
                            invoiceItem.Damaged += damagedQty;
                            invoiceItem.Available = invoiceItem.Quantity - (invoiceItem.Accepted + invoiceItem.Damaged);
                        }

                    }
                }
            }
        }

        public async Task<bool> UpdateRangeAsync(IEnumerable<WarehouseItem> WarehouseItems)
        {
            try
            {
                _UoW.WarehouseItemRepository.UpdateRange(WarehouseItems);
                return await _UoW.SaveChangesAsync(false) > 0;
            }
            catch (Exception ex)
            {

            }
            return false;
        }

        private static int SetQuantity(int? invoiceItemQuantity)
        {
            return (invoiceItemQuantity != null && invoiceItemQuantity > 0 ? invoiceItemQuantity.Value : 0);
        }
    }
}