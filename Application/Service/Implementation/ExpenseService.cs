using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Expense;
using Application.ViewModels.Treasury;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Expenses;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class ExpenseService : ServiceBase<Expense>, IExpenseService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ITreasuryTransactionService _treasuryTransactionService;

        public ExpenseService(IMapper mapper, UnitOfWork uoW, ITreasuryTransactionService treasuryTransactionService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _treasuryTransactionService = treasuryTransactionService;
        }

        public async Task<bool> AddAsync(ExpenseVM expensevm)
        {

            try
            {
                var Expense = _mapper.Map<Expense>(expensevm);

                await _UoW.Expenses.AddAsync(Expense);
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

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.Expenses.Any(e => e.Id == id && e.Hidden != true);
        }

        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var Expense = await _UoW.Expenses.GetByIdAsync(id);
                if (Expense != null)
                {

                    Expense.Deleted = true;
                    _UoW.Expenses.Update(Expense);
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

        public async Task<IEnumerable<ExpenseVM>> GetAllAsync()
        {
            return await _UoW.Expenses.GetProjectionAsync<ExpenseVM>(config: _mapper.ConfigurationProvider, language: "en",
                                predicate: e => e.Deleted != true,
                                orderBy: q => q.OrderBy(a => a.Id));
        }

        public async Task<JqueryDataTablesPagedResults<ExpenseDataTableVM>> GetDatatableAsync(JqueryDataTablesParameters table, string? salesId = null, ManageTreasuryFilter? filter = null)
        {
            try
            {
                DateTime? startDate = null;
                DateTime? endDate = null;
                if (filter != null && !string.IsNullOrWhiteSpace(filter.Date))
                {
                    string[] dates = filter.Date.Split(" - ");
                    startDate = dates[0].ConvertToDate("yyyy-MM-dd");
                    endDate = dates[1].ConvertToDate("yyyy-MM-dd");
                }

                string? searchTerm = string.Empty;

                if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
                {
                    searchTerm = table.Search.Value.Trim().ToLower();
                }
                return await _UoW.Expenses.GetDataTableProjectionAsync<ExpenseDataTableVM>(
                query: query => query.Where(c => !c.Deleted
                     && (string.IsNullOrWhiteSpace(salesId) || c.SaLesId == salesId)
                     && (filter == null || filter.TransactionType == null || c.Transactiontype == filter.TransactionType.Value)
                     && (filter == null || filter.Status == null || c.Status == filter.Status.Value)
                     && (string.IsNullOrWhiteSpace(searchTerm) || c.SaLes.Email.ToLower().Contains(searchTerm))
                     && (string.IsNullOrWhiteSpace(searchTerm) || c.CreatedBy.Email.ToLower().Contains(searchTerm))
                     && (string.IsNullOrWhiteSpace(searchTerm) || c.CreatedBy.Email.ToLower().Contains(searchTerm))
                     && (startDate == null || endDate == null || c.CreatedOnUtc.Date >= startDate.Value.Date && c.CreatedOnUtc.Date <= endDate.Value.Date))
                .OrderByDescending(c => c.CreatedOnUtc)
                .ThenByDescending(c => c.Id)
                .AsNoTracking(),
                     table: table,
                     config: _mapper.ConfigurationProvider);
            }
            catch (Exception ex)
            {

            }
            return null;
        }


        public async Task<ExpenseVM?> GetExpenseAsync(int id)
        {
            return await _UoW.Expenses.GetFirstProjectionAsync<ExpenseVM>(config: _mapper.ConfigurationProvider,
                       predicate: e => e.Id == id);
        }

        public async Task<(bool Succeeded, string? Error)> ApproveExpense(int id, string userId)
        {
            bool result = false;
            try
            {
                var executionStrategy = _UoW.StartExecutionStrategy();
                await executionStrategy.ExecuteAsync(
                async () =>
                {
                    using var transaction = _UoW.BeginTransaction();
                    try
                    {
                        var expenseVM = await GetExpenseAsync(id);

                        if (expenseVM != null)
                        {
                            expenseVM.Status = RequestStatus.Approved;
                            expenseVM.UpdatedById = userId;
                            expenseVM.UpdatedOnUtc = Extantion.AddUtcTime();
                            var expenseTransaction = _mapper.Map<ExpenseTransactionVM>(expenseVM);
                            var treasuryTransactionResult = await _treasuryTransactionService.AddExpenseTransactionAsync(expenseTransaction);
                            if (treasuryTransactionResult)
                            {
                                await UpdateAsync(expenseVM);
                                await _UoW.SaveChangesAsync(isTransaction: false);

                                transaction.Commit();
                                result = true;

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        result = false;
                    }



                });
            }
            catch (Exception ex)
            {

            }

            if (result)
                return (result, null);

            PushLog(Message(CommandResultType.UpdateFailed));

            return (false, "An error occurred");

        }

        public async Task<bool> UpdateAsync(ExpenseVM expense)
        {
            try
            {
                var Expense = await _UoW.Expenses.GetByIdAsync(expense.Id);
                if (Expense != null)
                {
                    Expense.Amount = expense.Amount;
                    Expense.Reason = expense.Reason;
                    Expense.SaLesId = expense.SaLesId;
                    Expense.Status = expense.Status;
                    Expense.Transactiontype = expense.Transactiontype;
                    Expense.UpdatedById = expense.UpdatedById;


                    Expense.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.Expenses.Update(Expense);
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
    }
}
