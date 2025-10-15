using Application.ViewModels.Invoices;
using Application.ViewModels.ReturnsVMs;
using Domain.Models.Invoice;

namespace Application.Service.Stratege;

public interface IReturenItemsStrategy
{
    Task<ReturnItemsResult> Return(Invoice invoice, IEnumerable<ModifiedInvoiceExcelVM>? UpdatedQuantities);
}
