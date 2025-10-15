using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Invoices;
using Application.ViewModels.InvoiceTransactions;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models.InvoiceTransactions;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class InvoiceTransactionService : ServiceBase<InvoiceTransaction>, IInvoiceTransactionService
{
    private readonly IMapper _mapper;
    private readonly UnitOfWork _UoW;

    public InvoiceTransactionService(IMapper mapper, UnitOfWork uoW)
    {
        _mapper = mapper;
        _UoW = uoW;
    }

    public async Task<AdminResponse> AddAsync(CreateInvoiceTransactionVM model)
    {
        try
        {
            var invocieTransaction = _mapper.Map<InvoiceTransaction>(model);

            var invoicePrices = await _UoW.InvoiceRepository.GetQuery().AsNoTracking().Where(c => c.Id == model.InvoiceId).Select(c => new { c.Total, c.PaidAmount }).FirstOrDefaultAsync();
            var totalPaid = invoicePrices?.PaidAmount ?? 0.00M;
            var requiredTotalPrice = invoicePrices?.Total ?? 0.00M;


            var amount = model.Type == Domain.Models.Constants.TransactionType.Credit ? invocieTransaction.Amount : -invocieTransaction.Amount;

            var paymentDifference = requiredTotalPrice - (totalPaid + amount);
            if (paymentDifference < 0)
                return new AdminResponse
                {
                    Succeeded = false,
                    Errors = new List<ErrorRequestViewModel>
                    {
                        new() { Code="Amount" , Description = $"Paid amount bigger than the total price , you should pay {requiredTotalPrice - totalPaid}" }
                    }
                };

            await _UoW.invoiceTransactionRepository.AddAsync(invocieTransaction);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.CreationSuccess));
                return new AdminResponse { Succeeded = true };
            }

        }
        catch (Exception)
        {

        }
        PushLog(Message(CommandResultType.CreationFailed));

        return new AdminResponse { Succeeded = false };
    }

    public async Task<decimal> GetInvoicePaidAmount(int invoiceId)
    {
        return await _UoW.invoiceTransactionRepository.GetQuery().Where(e => e.InvoiceId == invoiceId && e.Type == Domain.Models.Constants.TransactionType.Credit).SumAsync(e => e.Amount);
    }

    public async Task<IEnumerable<InvoiceTransactionTableVM>> GetAllAsync(int invoiceId)
    {
        return await _UoW.invoiceTransactionRepository.GetProjectionAsync<InvoiceTransactionTableVM>(config: _mapper.ConfigurationProvider,
            predicate: e => e.InvoiceId == invoiceId);
    }

    public async Task<bool> DeductTransactionAsync(DeductTransactionVM deductTransaction)
    {
        try
        {
            var invoiceTransaction = _mapper.Map<InvoiceTransaction>(deductTransaction);
            invoiceTransaction.Type = Domain.Models.Constants.TransactionType.Debit;

            await _UoW.invoiceTransactionRepository.AddAsync(invoiceTransaction);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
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
