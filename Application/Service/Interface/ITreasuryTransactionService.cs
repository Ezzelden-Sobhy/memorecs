using Application.Service.Interface.Base;
using Application.ViewModels.Expense;
using Application.ViewModels.Invoices;
using Application.ViewModels.Treasury;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface;

public interface ITreasuryTransactionService : IService
{
    Task<bool> AddUpfrontTransactionAsync(InvoiceTransactionVM invoice);
    Task<bool> DeductTransactionAsync(DeductTransactionVM deductTransaction);
    public Task<bool> AddPartiallyTransactionAsync(InvoiceTransactionVM InvoiceTransactionVM);
    Task<JqueryDataTablesPagedResults<TreasuryTransactionDatatableVM>> GetDatatableAsync(JqueryDataTablesParameters table, ManageTreasuryFilter? filter = null);
    public Task<bool> AddExpenseTransactionAsync(ExpenseTransactionVM expenseTransaction);
    Task<bool> AddTransactionAsync(CreateTransactionVM createTransactionVM);
}