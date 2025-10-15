using Application.Service.Interface.Base;
using Application.ViewModels.Invoices;
using Application.ViewModels.Warehouse.WarehouseItem;
using Domain.Models.Invoice;
using Domain.Models.Warehouse.WarehouseItem;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;


namespace Application.Service.Interface
{
    public interface IWarehouseItemService : IService
    {
        Task<IEnumerable<WarehouseItemVM>> GetAllAsync(int WarehouseId, bool hidden = false);
        Task<IEnumerable<WarehouseItemVM>> GetListOfProductsAsync(int WarehouseId);

        Task<JqueryDataTablesPagedResults<WarehouseItemDatatable>> GetWarehouseItemsListDataTableAsync(JqueryDataTablesParameters table, int id);

        Task<WarehouseItemVM?> GetWarehouseItemAsync(int id, bool hidden = false);
        Task<int> GetCountAsync(bool hidden = false);

        Task<bool> AddAsync(WarehouseItemVM warehouseItem);

        Task<bool> UpdateAsync(WarehouseItemVM warehouseItem);

        Task<bool> DeleteAsync(int id, string currentUserId);

        Task<bool> AnyAsync(int id);
        Task<IEnumerable<WarehouseItem>> GetAllAsync(IEnumerable<int> ids);
        void UpdateWarehouseItemsBalance(Invoice invoice, IEnumerable<WarehouseItem> WarehouseItems, IEnumerable<InvoiceItemForUpdateQuantities>? invoiceItemForUpdateQuantities = null, IEnumerable<ModifiedInvoiceExcelVM>? invoiceItemForUpdatedExcelQuantities = null);
        Task<bool> UpdateRangeAsync(IEnumerable<WarehouseItem> WarehouseItems);

    }
}
