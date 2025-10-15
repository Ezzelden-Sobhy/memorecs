using Application.Service.Interface.Base;
using Application.ViewModels.Expense;
using Application.ViewModels.Treasury;
using Domain.Models.Expenses;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface;

public interface IExpenseService : IService
{
    Task<bool> AddAsync(ExpenseVM expensevm);
    Task<IEnumerable<ExpenseVM>> GetAllAsync();
    Task<ExpenseVM?> GetExpenseAsync(int id);
    Task<bool> UpdateAsync(ExpenseVM Product);
    Task<bool> DeleteAsync(int id, string currentUserId);
    Task<bool> AnyAsync(int id);
    Task<JqueryDataTablesPagedResults<ExpenseDataTableVM>> GetDatatableAsync(JqueryDataTablesParameters table, string? salesId = null, ManageTreasuryFilter? ExpenseFilter = null);
    Task<(bool Succeeded, string? Error)> ApproveExpense(int id, string userId);
}
