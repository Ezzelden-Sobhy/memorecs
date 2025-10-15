using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Data.UnitOfWork;
using Domain.Models.Record;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class InvoiceItemWithRecordService : ServiceBase<InvoiceItemWithRecord>, IInvoiceItemWithRecordService
    {
        private readonly UnitOfWork _uow;

        public InvoiceItemWithRecordService(UnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> DeleteRangeAsync(IEnumerable<int> invoiceItemsIds)
        {
            try
            {

                var invoiceItemWithRecords = await GetAllAsync(invoiceItemsIds);
                if (invoiceItemWithRecords != null && invoiceItemWithRecords.Any())
                {
                    _uow.InvoiceItemWithRecordRepository.DeleteRange(invoiceItemWithRecords);

                    return await _uow.SaveChangesAsync(false) > 0;
                }
            }
            catch (Exception ez)
            {

            }
            return false;
        }
        public async Task<bool> DeleteRangeAsync(IEnumerable<InvoiceItemWithRecord> InvoiceItemWithRecordss)
        {
            try
            {
                _uow.InvoiceItemWithRecordRepository.DeleteRange(InvoiceItemWithRecordss);
                return await _uow.SaveChangesAsync(false) > 0;
            }
            catch (Exception ez)
            {

            }
            return false;
        }
        async Task<IEnumerable<InvoiceItemWithRecord>> GetAllAsync(IEnumerable<int> invoiceItemsIds)
        {
            return await _uow.InvoiceItemWithRecordRepository
                .GetAsync(predicate: c => invoiceItemsIds.Contains(c.InvoiceItemId),
                isTracked: true);
        }


        public async Task<IEnumerable<int?>> GetRecordsIdsByInvoiceItemsAsync(IEnumerable<int> invoiceItemsIds)
        {
            return await _uow.InvoiceItemWithRecordRepository.GetQuery(WriteContext: true)
                .Where(c => invoiceItemsIds.Contains(c.InvoiceItemId))
                .Select(c => c.RecordId).ToListAsync();
        }

        public async Task<IEnumerable<InvoiceItemWithRecord>> GetInvoiceItemsWithRecordsAsync(IEnumerable<int> ids)
        {
            return await _uow.InvoiceItemWithRecordRepository.GetQuery(WriteContext: true)
                .Where(c => ids.Contains(c.Id))
                .Include(c => c.InvoiceItem)
                .Include(c => c.Record)
                .ToListAsync();
        }
        public async Task<IEnumerable<InvoiceItemWithRecord>> GetInvoiceItemsWithRecordsByInvoiceIdAsync(int invoiceId)
        {
            return await _uow.InvoiceItemWithRecordRepository.GetQuery(WriteContext: true)
                .Where(c => c.InvoiceItem.InvoiceId == invoiceId)
                .Include(c => c.InvoiceItem)
                .Include(c => c.Record)
                .ToListAsync();
        }
    }
}
