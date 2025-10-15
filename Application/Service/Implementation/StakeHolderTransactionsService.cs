using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.StakeHolderTransaction;
using Application.ViewModels.Treasury;
using AutoMapper;
using Data.Context;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Expenses;
using Domain.Models.StakeHolder;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class StakeHolderTransactionsService : ServiceBase<Expense>, IStakeHolderTransaction
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly IEmailSender _emailSender;
        private readonly IConfigurationService _configurationRepository;
        private readonly ReadDBContext _db;

        public StakeHolderTransactionsService(IMapper mapper, IEmailSender emailSender, IConfigurationService configurationRepository, UnitOfWork uoW, ReadDBContext db)
        {
            _mapper = mapper;
            _emailSender = emailSender;
            _configurationRepository = configurationRepository;
            _UoW = uoW;
            _db = db;
        }
        public async Task<bool> AddAsync(StakeHolderTransactionVM stakeHolderTransactionVM)
        {
            try
            {
                var stakeHolderTransaction = _mapper.Map<StakeHolderTransaction>(stakeHolderTransactionVM);

                await _UoW.StakeHolderTransactions.AddAsync(stakeHolderTransaction);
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
            return await _UoW.StakeHolderTransactions.Any(e => e.Id == id && e.Hidden != true);
        }

        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var StakeHolderTransaction = await _UoW.StakeHolderTransactions.GetByIdAsync(id);
                if (StakeHolderTransaction != null)
                {

                    StakeHolderTransaction.Deleted = true;
                    _UoW.StakeHolderTransactions.Update(StakeHolderTransaction);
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

        public async Task<IEnumerable<StakeHolderTransactionVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.StakeHolderTransactions.GetProjectionAsync<StakeHolderTransactionVM>(config: _mapper.ConfigurationProvider, language: "en",
                                           predicate: e => (e.Hidden != hidden || hidden == false) && e.Deleted != true,
                                           orderBy: q => q.OrderBy(a => a.Id));
        }

        public async Task<StakeHolderTransactionVM?> GetStakeHolderTransactionAsync(int id, bool hidden = false)
        {
            return await _UoW.StakeHolderTransactions.GetFirstProjectionAsync<StakeHolderTransactionVM>(config: _mapper.ConfigurationProvider,
                                 predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }

        public async Task<bool> UpdateAsync(StakeHolderTransactionVM stakeHolderTransaction)
        {
            try
            {
                var StakeHolderTransaction = await _UoW.StakeHolderTransactions.GetByIdAsync(stakeHolderTransaction.Id);
                if (StakeHolderTransaction != null)
                {
                    StakeHolderTransaction.Amount = stakeHolderTransaction.Amount;
                    StakeHolderTransaction.Reason = stakeHolderTransaction.Reason;
                    StakeHolderTransaction.StakeHolderId = stakeHolderTransaction.StakeHolderId;
                    StakeHolderTransaction.Status = stakeHolderTransaction.Status;
                    StakeHolderTransaction.Transactiontype = stakeHolderTransaction.Transactiontype;
                    StakeHolderTransaction.UpdatedById = stakeHolderTransaction.UpdatedById;


                    StakeHolderTransaction.UpdatedOnUtc = Extantion.AddUtcTime();
                    _UoW.StakeHolderTransactions.Update(StakeHolderTransaction);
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

        public async Task<JqueryDataTablesPagedResults<StakeholderTransactionDatatable>> GetDatatableAsync(JqueryDataTablesParameters table, string stakeholderId, ManageTreasuryFilter? filter = null)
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
                return await _UoW.StakeHolderTransactions.GetDataTableProjectionAsync<StakeholderTransactionDatatable>(
                query: query => query.Where(c => c.StakeHolderId == stakeholderId
                     && !c.Deleted
                     && (filter == null || filter.TransactionType == null || c.Transactiontype == filter.TransactionType.Value)
                     && (string.IsNullOrWhiteSpace(searchTerm) || c.UpdatedBy.Email.ToLower().Contains(searchTerm))
                     && (filter == null || filter.Status == null || c.Status == filter.Status.Value)
                     && (startDate == null || endDate == null || c.CreatedOnUtc.Date >= startDate.Value.Date && c.CreatedOnUtc.Date <= endDate.Value.Date))
                     .AsNoTracking(),
                     table: table,
                     config: _mapper.ConfigurationProvider);
            }
            catch (Exception ex)
            {

            }
            return null;
        }

    }
}
