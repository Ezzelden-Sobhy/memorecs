using Application.ViewModels.Invoices;
using Domain.Models.Invoice;

namespace Application.Service.Interface
{
    public interface IInvoiceTransactionCalculations
    {
        Task DeductAmountTransaction(Invoice invoice, decimal amounToDeduct, bool fromPartialPay = false, string? note = null);
        Task AppendAmountTransaction(InvoiceTransactionVM invoice);
    }
}
