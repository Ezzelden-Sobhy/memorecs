using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Treasury;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Treasury;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class TreasuryService : ServiceBase<Treasury>, ITreasuryService
{

    private readonly IMapper _mapper;
    private readonly UnitOfWork _UoW;


    public TreasuryService(IMapper mapper, UnitOfWork uoW)
    {
        _mapper = mapper;
        _UoW = uoW;

    }

    private async Task<bool> AddAsync(Treasury treasury)
    {
        try
        {
            await _UoW.TreasuryRepository.AddAsync(treasury);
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

    public async Task<decimal> GetTotal()
    {
        return await _UoW.TreasuryRepository.GetQuery().AsNoTracking().Select(e => e.Balance).FirstOrDefaultAsync();
    }

    public async Task<Treasury?> GetTreasuryAsync()
    {
        return await _UoW.TreasuryRepository.GetQuery(WriteContext: true).FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateTreasuty(Treasury treasury)
    {
        try
        {

            _UoW.TreasuryRepository.Update(treasury);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.UpdateSuccess));
                return true;
            }
        }
        catch (Exception ex)
        {

        }
        PushLog(Message(CommandResultType.UpdateFailed));

        return false;
    }

    public async Task<TreasuryInfoVM?> GetTreasuryInfoVMAsync()
    {
        var treasuryInfoVM = await _UoW.TreasuryRepository.GetFirstProjectionAsync<TreasuryInfoVM>(config: _mapper.ConfigurationProvider);
        if (treasuryInfoVM == null)
        {
            var treasury = new Treasury { Balance = 0.00M, LastBalance = 0.0M, CreatedOnUtc = Extantion.AddUtcTime(), UpdatedOnUtc = Extantion.AddUtcTime() };
            var treasuryCreated = await AddAsync(treasury);
            if (treasuryCreated)
                treasuryInfoVM = _mapper.Map<TreasuryInfoVM>(treasury);
        }
        return treasuryInfoVM;
    }


    public async Task<(bool Succeeded, string? Error)> AddAmount(CreateTransactionVM model)
    {
        try
        {
            var treasury = await GetTreasuryAsync();
            if (treasury != null)
            {
                treasury.LastBalance = treasury.Balance;
                treasury.Balance = (model.Transactiontype == TransactionType.Credit) ? treasury.Balance += model.Amount : treasury.Balance -= model.Amount;

                await _UoW.TreasuryTransactions.AddAsync(new TreasuryTransaction
                {
                    TreasuryTransactionFrom = TreasuryTransactionFrom.Treasury,
                    TreasuryTransactionType = model.Transactiontype,
                    LastBalance = treasury.LastBalance,
                    Amount = (model.Transactiontype == TransactionType.Credit) ? model.Amount : -model.Amount,
                    TreasuryId = treasury.Id,
                    CreatedById = model.CreatedById,
                    UpdatedById = model.CreatedById,
                    Note = model.Note,
                    CreatedOnUtc = Extantion.AddUtcTime(),
                    UpdatedOnUtc = Extantion.AddUtcTime(),
                });
                return (await _UoW.SaveChangesAsync(false) > 0, null);
            }
        }
        catch (Exception ex)
        {

        }
        return (false, "An error occurred");
    }
}