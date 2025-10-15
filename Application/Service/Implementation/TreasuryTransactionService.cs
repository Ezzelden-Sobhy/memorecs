using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Expense;
using Application.ViewModels.Invoices;
using Application.ViewModels.Treasury;
using AutoMapper;
using Data.Context;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Treasury;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class TreasuryTransactionService : ServiceBase<TreasuryTransaction>, ITreasuryTransactionService
{

    private readonly UnitOfWork _UoW;
    private readonly IMapper _mapper;
    private readonly ReadDBContext _db;

    public TreasuryTransactionService(UnitOfWork uoW, IMapper mapper, ReadDBContext db)
    {
        _UoW = uoW;
        _mapper = mapper;
        _db = db;
    }


    public async Task<bool> AddUpfrontTransactionAsync(InvoiceTransactionVM invoice)
    {
        try
        {
            if (invoice != null && invoice.PayType == InvoicePayType.UpFront)
            {
                var getTreasury = await _UoW.TreasuryRepository.GetQuery().FirstOrDefaultAsync();
                if (getTreasury == null)
                {
                    await _UoW.TreasuryRepository.AddAsync(new Treasury()
                    {
                        CreatedById = invoice.CreatedBy,
                        UpdatedById = invoice.CreatedBy,
                        Balance = 0,
                        LastBalance = 0,
                    });
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        getTreasury = await _UoW.TreasuryRepository.GetQuery().FirstOrDefaultAsync();
                    }
                }
                if (getTreasury != null)
                {
                    var credit = invoice.Status == InvoiceStatus.RequestToSell;
                    var treasuryTransaction = new TreasuryTransaction
                    {
                        CreatedById = invoice.CreatedBy,
                        UpdatedById = invoice.CreatedBy,
                        TreasuryId = getTreasury.Id,
                        Amount = invoice.TotalPrice,
                        LastBalance = getTreasury.Balance,
                        TreasuryTransactionType = credit ? Domain.Models.Constants.TransactionType.Credit : Domain.Models.Constants.TransactionType.Debit,
                        TreasuryTransactionFrom = TreasuryTransactionFrom.Invoice,
                        InvoiceId = invoice.InvoiceId,
                        WarehouseId = invoice.WarehouseId,
                    };

                    await _UoW.TreasuryTransactions.AddAsync(treasuryTransaction);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        getTreasury.LastBalance = getTreasury.Balance;
                        getTreasury.Balance = credit ? getTreasury.Balance += invoice.TotalPrice : getTreasury.Balance -= invoice.TotalPrice;
                        _UoW.TreasuryRepository.Update(getTreasury);

                        await _UoW.SaveChangesAsync(isTransaction: false);
                        PushLog(Message(CommandResultType.CreationSuccess));
                        return true;
                    }
                }

            }
        }
        catch (Exception e)
        {
        }

        return false;
    }
    public async Task<bool> DeductTransactionAsync(DeductTransactionVM deductTransaction)
    {
        try
        {
            if (deductTransaction != null)
            {
                var treasury = await _UoW.TreasuryRepository.GetQuery().FirstOrDefaultAsync();
                if (treasury != null)
                {
                    var treasuryTransaction = new TreasuryTransaction
                    {
                        CreatedById = deductTransaction.CreatedBy,
                        UpdatedById = deductTransaction.CreatedBy,
                        TreasuryId = treasury.Id,
                        Amount = deductTransaction.AmounToDeduct,
                        LastBalance = treasury.Balance,
                        TreasuryTransactionType = Domain.Models.Constants.TransactionType.Debit,
                        TreasuryTransactionFrom = TreasuryTransactionFrom.Invoice,
                        InvoiceId = deductTransaction.InvoiceId,
                        WarehouseId = deductTransaction.WarehouseId,
                        Note = deductTransaction.Note
                    };

                    await _UoW.TreasuryTransactions.AddAsync(treasuryTransaction);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        treasury.LastBalance = treasury.Balance;
                        treasury.Balance += deductTransaction.AmounToDeduct;
                        _UoW.TreasuryRepository.Update(treasury);

                        await _UoW.SaveChangesAsync(isTransaction: false);
                        PushLog(Message(CommandResultType.CreationSuccess));
                        return true;
                    }
                }

            }
        }
        catch (Exception e)
        {
        }

        return false;
    }

    public async Task<bool> AddPartiallyTransactionAsync(InvoiceTransactionVM InvoiceTransactionVM)
    {
        try
        {
            if (InvoiceTransactionVM != null && InvoiceTransactionVM.PayType == InvoicePayType.Partially && InvoiceTransactionVM.TotalPrice > 0)
            {
                var treasury = await _UoW.TreasuryRepository.GetQuery().FirstOrDefaultAsync();
                if (treasury != null)
                {
                    var treasuryTransaction = new TreasuryTransaction
                    {
                        CreatedById = InvoiceTransactionVM.CreatedBy,
                        UpdatedById = InvoiceTransactionVM.CreatedBy,
                        TreasuryId = treasury.Id,
                        Amount = InvoiceTransactionVM.TotalPrice,
                        LastBalance = treasury.Balance,
                        TreasuryTransactionType = InvoiceTransactionVM.TreasuryType,
                        TreasuryTransactionFrom = TreasuryTransactionFrom.Invoice,
                        InvoiceId = InvoiceTransactionVM.InvoiceId,
                        WarehouseId = InvoiceTransactionVM.WarehouseId,
                        Note = InvoiceTransactionVM.Note
                    };

                    await _UoW.TreasuryTransactions.AddAsync(treasuryTransaction);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        treasury.LastBalance = treasury.Balance;
                        treasury.Balance = InvoiceTransactionVM.TreasuryType == TransactionType.Credit ? treasury.Balance += InvoiceTransactionVM.TotalPrice : treasury.Balance -= InvoiceTransactionVM.TotalPrice;
                        _UoW.TreasuryRepository.Update(treasury);
                        await _UoW.SaveChangesAsync(isTransaction: false);
                        PushLog(Message(CommandResultType.CreationSuccess));
                        return true;
                    }
                }
            }
        }
        catch (Exception e)
        {
        }
        return false;
    }
    public async Task<JqueryDataTablesPagedResults<TreasuryTransactionDatatableVM>> GetDatatableAsync(JqueryDataTablesParameters table, ManageTreasuryFilter? filter = null)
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
            return await _UoW.TreasuryTransactions.GetDataTableProjectionAsync<TreasuryTransactionDatatableVM>(
            query: query => query.Where(c => !c.Deleted
                 && (filter == null || filter.TransactionType == null || c.TreasuryTransactionType == filter.TransactionType.Value)
                 && (filter == null || filter.From == null || c.TreasuryTransactionFrom == filter.From.Value)
                 && (string.IsNullOrWhiteSpace(searchTerm) || c.UpdatedBy.Email.ToLower().Contains(searchTerm))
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
    public async Task<bool> AddAsync(TreasuryTransactionVM treasuryTransactionVM)
    {
        try
        {

            var treasuryTransaction = _mapper.Map<TreasuryTransaction>(treasuryTransactionVM);

            await _UoW.TreasuryTransactions.AddAsync(treasuryTransaction);

            await _UoW.SaveChangesAsync(isTransaction: false);
            PushLog(Message(CommandResultType.CreationSuccess));
            return true;

        }
        catch (Exception e)
        {
        }
        return false;
    }

    public async Task<bool> AddExpenseTransactionAsync(ExpenseTransactionVM expenseTransaction)
    {
        try
        {

            var treasury = await _UoW.TreasuryRepository.GetQuery(true).FirstOrDefaultAsync();
            if (treasury != null)
            {
                var treasuryTransaction = new TreasuryTransaction
                {
                    CreatedById = expenseTransaction.CreatedById,
                    UpdatedById = expenseTransaction.UpdatedById,
                    TreasuryId = treasury.Id,
                    Amount = (expenseTransaction.Transactiontype == TransactionType.Credit) ? expenseTransaction.Amount : -expenseTransaction.Amount,
                    LastBalance = treasury.Balance,
                    TreasuryTransactionType = expenseTransaction.Transactiontype,
                    TreasuryTransactionFrom = TreasuryTransactionFrom.SalesExpenses,
                    Note = expenseTransaction.Reason
                };

                await _UoW.TreasuryTransactions.AddAsync(treasuryTransaction);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    treasury.LastBalance = treasury.Balance;
                    treasury.Balance = (expenseTransaction.Transactiontype == TransactionType.Credit) ? (treasury.Balance += expenseTransaction.Amount) : (treasury.Balance -= expenseTransaction.Amount);
                    _UoW.TreasuryRepository.Update(treasury);
                    await _UoW.SaveChangesAsync(isTransaction: false);
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }

            }

        }
        catch (Exception e)
        {
        }
        return false;
    }
    public async Task<bool> AddTransactionAsync(CreateTransactionVM createTransactionVM)
    {
        try
        {

            var treasury = await _UoW.TreasuryRepository.GetQuery().FirstOrDefaultAsync();
            if (treasury != null)
            {
                var treasuryTransaction = new TreasuryTransaction
                {
                    CreatedById = createTransactionVM.CreatedById,
                    UpdatedById = createTransactionVM.CreatedById,
                    TreasuryId = treasury.Id,
                    Amount = createTransactionVM.Amount,
                    LastBalance = treasury.Balance,
                    TreasuryTransactionType = createTransactionVM.Transactiontype,
                    TreasuryTransactionFrom = TreasuryTransactionFrom.Others,
                    Note = createTransactionVM.Note,
                    CreatedOnUtc = Extantion.AddUtcTime(),
                    UpdatedOnUtc = Extantion.AddUtcTime(),
                };

                await _UoW.TreasuryTransactions.AddAsync(treasuryTransaction);
                await _UoW.SaveChangesAsync(isTransaction: false);
                PushLog(Message(CommandResultType.CreationSuccess));
                return true;

            }

        }
        catch (Exception e)
        {
        }
        return false;
    }
}