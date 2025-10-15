using Application.Service.Interface;
using Application.ViewModels.Invoices;
using Application.ViewModels.ReturnsVMs;
using AutoMapper;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Invoice;
using Domain.Models.Record;
using Record = Domain.Models.Record.Record;
namespace Application.Service.Stratege;

public class ReturnDamaged : IReturenItemsStrategy
{

    private readonly IRecordService _recordService;
    private readonly IInvoiceItemWithRecordService _invoiceItemWithRecordService;
    private readonly IWarehouseItemService _warehouseItemService;
    private readonly IInvoiceTransactionCalculations _invoiceTransactionCalculations;
    private readonly IMapper _mapper;
    private readonly IInvoiceItemService _invoiceItemService;

    public ReturnDamaged(IRecordService recordService, IInvoiceItemWithRecordService invoiceItemWithRecordService, IWarehouseItemService warehouseItemService, IInvoiceTransactionCalculations invoiceTransactionCalculations, IMapper mapper, IInvoiceItemService invoiceItemService)
    {

        _recordService = recordService;
        _invoiceItemWithRecordService = invoiceItemWithRecordService;
        _warehouseItemService = warehouseItemService;
        _invoiceTransactionCalculations = invoiceTransactionCalculations;
        _mapper = mapper;
        _invoiceItemService = invoiceItemService;
    }

    public async Task<ReturnItemsResult> Return(Invoice invoice, IEnumerable<ModifiedInvoiceExcelVM>? UpdatedQuantities)
    {
        var response = new ReturnItemsResult();

        try
        {

            var WarehouseItemsIds = invoice.Items?.Select(c => c.WarehouseItemId).ToList() ?? new List<int>();

            if (WarehouseItemsIds.Count == 0)
                throw new Exception();

            var WarehouseItems = await _warehouseItemService.GetAllAsync(WarehouseItemsIds);

            if (WarehouseItems is not null && WarehouseItems.Any())
            {
                var invoiceItemsIds = invoice.Items?.Select(c => c.Id)?.ToList() ?? new List<int>();

                #region Update Warehouse Items


                var prepareInvoiceItemRecordsForUpdate = await _invoiceItemService.GetInvoiceItemForUpdateQuantitiesAsync(invoiceItemsIds);


                var damagedRecordsToUpdate = new List<Record>();
                var allUpdatedRecords = new List<Record>();
                var invoiceItemsWithRecordToDelete = new List<InvoiceItemWithRecord>();

                foreach (var item in prepareInvoiceItemRecordsForUpdate)
                {
                    invoiceItemsWithRecordToDelete.AddRange(item.InvoiceItemWithRecords);
                    damagedRecordsToUpdate.AddRange(item.InvoiceItemWithRecords.Select(c => c.Record));
                }

                _warehouseItemService.UpdateWarehouseItemsBalance(invoice, WarehouseItems);

                #endregion

                #region Update Records

                if (damagedRecordsToUpdate is not null && damagedRecordsToUpdate.Any())
                {
                    damagedRecordsToUpdate = damagedRecordsToUpdate.Where(c => c != null).ToList();

                    foreach (var record in damagedRecordsToUpdate)
                    {
                        record.Damaged = true;
                        record.InvoiceItemWithRecord = null;
                        

                    }
                    allUpdatedRecords.AddRange(damagedRecordsToUpdate);

                }

                await _recordService.UpdateRangeAsync(allUpdatedRecords);

                #endregion

                #region Delete Invoice Items With Record
                if (invoice.ReferenceInvoiceId != null)
                {
                    var oldReferenceRecordsToRemove = await _invoiceItemWithRecordService.GetInvoiceItemsWithRecordsByInvoiceIdAsync(invoice.ReferenceInvoiceId.Value);
                    await _invoiceItemWithRecordService.DeleteRangeAsync(oldReferenceRecordsToRemove);
                }

                await _invoiceItemWithRecordService.DeleteRangeAsync(invoiceItemsWithRecordToDelete);
                #endregion

                if (invoice.InvoicePayType == InvoicePayType.Partially && invoice.ReferenceInvoice != null)
                    invoice.ReferenceInvoice.InvoiceStep = InvoiceStep.Completed;

                invoice.InvoiceStep = InvoiceStep.Completed;


                invoice.UpdatedOnUtc = Extantion.AddUtcTime();

                if (invoice.ReferenceInvoice != null && invoice.InvoicePayType != InvoicePayType.Free)
                {
                    if (invoice.ReferenceInvoice.PaidAmount > 0)
                        await _invoiceTransactionCalculations.DeductAmountTransaction(invoice, amounToDeduct: invoice.ReferenceInvoice.PaidAmount);

                    invoice.RemainingAmount = 0.00M;
                    invoice.PaidAmount = 0.00M;
                    invoice.InvoiceStep = InvoiceStep.Completed;
                    invoice.ReferenceInvoice.InvoiceStep = InvoiceStep.Completed;
                }



                response.Succeeded = true;
                return response;

            }
            else
                throw new Exception();
        }
        catch (Exception ex)
        {
            response.Succeeded = false;
            response.Error = "An error occured";

        }



        return response;
    }


}
