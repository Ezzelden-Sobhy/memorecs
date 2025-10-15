using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Invoices;
using Application.ViewModels.InvoiceTransactions;

namespace Application.Service.Interface;

public interface IInvoiceTransactionService : IService
{
    public Task<AdminResponse> AddAsync(CreateInvoiceTransactionVM model);
    public Task<IEnumerable<InvoiceTransactionTableVM>> GetAllAsync(int invoiceId);
    Task<decimal> GetInvoicePaidAmount(int invoiceId);
    Task<bool> DeductTransactionAsync(DeductTransactionVM deductTransaction);


}
