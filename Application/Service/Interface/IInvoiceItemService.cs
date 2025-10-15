using Application.Service.Interface.Base;
using Application.ViewModels.Charts;
using Application.ViewModels.Invoices;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface;

public interface IInvoiceItemService : IService
{
    Task<bool> AddAsync(InvoiceItemVM invoiceItemVm);
    Task<bool> UpdateAcceptedAndDamaged(PrepareInvoiceItemAcceptAndDamageVM invoiceItemVm);

    Task<(bool, int, int)> RemoveAsync(int id, string currentUserId);

    Task<InvoiceItemVM?> GetInvoiceItemAsync(int id, bool hidden = false);


    Task<JqueryDataTablesPagedResults<InvoiceItemDatatableVM>> GetWarehouseItemsListDataTableAsync(JqueryDataTablesParameters table, int id);
    Task<IEnumerable<InvoiceItemForUpdateQuantities>> GetInvoiceItemForUpdateQuantitiesAsync(List<int> invoiceItemsIds);

    Task<List<DonutChart<int>>> GetProductInOrders(DateTime startDate, DateTime endDate);

}