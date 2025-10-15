using Application.Service.Interface.Base;
using Application.ViewModels.Invoices;
using Application.ViewModels.Treasury;
using Application.ViewModels.Warehouse;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface;

public interface IWarehouseTreasuryTransactionService : IService
{
    Task<bool> AddUpfrontTransactionAsync(InvoiceTransactionVM invoice);
    Task<bool> DeductTransactionAsync(DeductTransactionVM deductTransaction);
    Task<bool> AddPartiallyTransactionAsync(InvoiceTransactionVM InvoiceTransactionVM);
    Task<IEnumerable<TreasuryTransactionVM>> GetAllAsync(int WarehouseId);
    Task<JqueryDataTablesPagedResults<WareHouseTransDataTableVM>> GetDatatableAsync(JqueryDataTablesParameters table, int warehouseId, ManageTreasuryFilter? filter = null);




}