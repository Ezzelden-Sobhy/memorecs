using Application.Service.Interface.Base;
using Domain.Models.Record;

namespace Application.Service.Interface
{
    public interface IInvoiceItemWithRecordService : IService
    {
        Task<IEnumerable<InvoiceItemWithRecord>> GetInvoiceItemsWithRecordsByInvoiceIdAsync(int invoiceId);
        Task<bool> DeleteRangeAsync(IEnumerable<int> invoiceItemsIds);
        Task<bool> DeleteRangeAsync(IEnumerable<InvoiceItemWithRecord> InvoiceItemWithRecords);
        Task<IEnumerable<int?>> GetRecordsIdsByInvoiceItemsAsync(IEnumerable<int> invoiceItemsIds);
        Task<IEnumerable<InvoiceItemWithRecord>> GetInvoiceItemsWithRecordsAsync(IEnumerable<int> invoiceItemsIds);
    }
}
