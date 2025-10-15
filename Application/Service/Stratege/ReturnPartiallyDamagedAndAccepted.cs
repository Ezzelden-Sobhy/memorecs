using Application.Service.Interface;
using Application.ViewModels.Invoices;
using Application.ViewModels.ReturnsVMs;
using AutoMapper;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Invoice;

namespace Application.Service.Stratege
{
    public class ReturnPartiallyDamagedAndAccepted : IReturenItemsStrategy
    {
        private readonly IRecordService _recordService;
        private readonly IWarehouseItemService _warehouseItemService;
        private readonly IInvoiceItemWithRecordService _invoiceItemWithRecordService;
        private readonly IInvoiceItemService _invoiceItemService;
        private readonly IInvoiceTransactionCalculations _invoiceTransactionCalculations;
        private readonly IMapper _mapper;

        public ReturnPartiallyDamagedAndAccepted(IRecordService recordService, IWarehouseItemService warehouseItemService, IInvoiceItemWithRecordService invoiceItemWithRecordService, IInvoiceItemService invoiceItemService, IInvoiceTransactionCalculations invoiceTransactionCalculations, IMapper mapper)
        {
            _recordService = recordService;
            _warehouseItemService = warehouseItemService;
            _invoiceItemWithRecordService = invoiceItemWithRecordService;
            _invoiceItemService = invoiceItemService;
            _invoiceTransactionCalculations = invoiceTransactionCalculations;
            _mapper = mapper;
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

                    if (UpdatedQuantities == null)
                        throw new Exception();


                    var prepareInvoiceItemRecordsForUpdate = await _invoiceItemService.GetInvoiceItemForUpdateQuantitiesAsync(invoiceItemsIds);


                    var returnedRecordsToUpdate = new List<Domain.Models.Record.Record>();
                    var damagedRecordsToUpdate = new List<Domain.Models.Record.Record>();
                    var allUpdatedRecords = new List<Domain.Models.Record.Record>();

                    var invoiceItemsWithRecordToDelete = new List<Domain.Models.Record.InvoiceItemWithRecord>();

                    foreach (var item in prepareInvoiceItemRecordsForUpdate)
                    {
                        var allInvoiceItemsWithRecordsIds = item.InvoiceItemWithRecords.Select(c => c.Id).ToList();

                        var returnInvoiceItemWithRecordIds = UpdatedQuantities
                        .Where(c => allInvoiceItemsWithRecordsIds.Contains(c.Id) && c.InvoiceItemStatus == InvoiceItemStatus.Returned)
                        .Select(c => c.Id)
                        .ToList();

                        var damagedInvoiceItemWithRecordIds = UpdatedQuantities
                        .Where(c => allInvoiceItemsWithRecordsIds.Contains(c.Id) && c.InvoiceItemStatus == InvoiceItemStatus.Damaged)
                        .Select(c => c.Id)
                        .ToList();

                        item.ReturnedQty = returnInvoiceItemWithRecordIds.Count();
                        item.DamagedQty = damagedInvoiceItemWithRecordIds.Count();

                        invoiceItemsWithRecordToDelete.AddRange(item.InvoiceItemWithRecords.Where(c => damagedInvoiceItemWithRecordIds.Contains(c.Id) || returnInvoiceItemWithRecordIds.Contains(c.Id)));
                        returnedRecordsToUpdate.AddRange(item.InvoiceItemWithRecords.Where(c => returnInvoiceItemWithRecordIds.Contains(c.Id)).Select(c => c.Record));
                        damagedRecordsToUpdate.AddRange(item.InvoiceItemWithRecords.Where(c => damagedInvoiceItemWithRecordIds.Contains(c.Id)).Select(c => c.Record));

                    }

                    _warehouseItemService.UpdateWarehouseItemsBalance(invoice, WarehouseItems, invoiceItemForUpdateQuantities: prepareInvoiceItemRecordsForUpdate);

                    #endregion

                    #region Update Records


                    if (returnedRecordsToUpdate is not null && returnedRecordsToUpdate.Any())
                    {
                        returnedRecordsToUpdate = returnedRecordsToUpdate.Where(c => c != null).ToList();
                        foreach (var record in returnedRecordsToUpdate)
                        {
                            record.RecordSRC = null;
                            record.Used = false;
                            record.InvoiceItemWithRecord = null;
                            record.RecordURLLink = null;
                            record.RecordType = RecordType.Voice;
                            record.RecordVisit = 0;
                        }
                        allUpdatedRecords.AddRange(returnedRecordsToUpdate);
                    }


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



                    invoice.CalculatePrice();


                    invoice.InvoiceStep = invoice.InvoicePayType == InvoicePayType.Partially ? InvoiceStep.PartiallyCompleted : InvoiceStep.Completed;

                    if (invoice.InvoicePayType == InvoicePayType.Partially && invoice.ReferenceInvoice != null)
                        invoice.ReferenceInvoice.InvoiceStep = InvoiceStep.Completed;

                    invoice.UpdatedOnUtc = Extantion.AddUtcTime();

                    if (invoice.ReferenceInvoice != null && invoice.InvoicePayType != InvoicePayType.Free)
                    {

                        var remaining = invoice.Total - invoice.ReferenceInvoice.PaidAmount;

                        if (remaining < 0)
                        {
                            invoice.RemainingAmount = 0.00M;
                            invoice.PaidAmount = invoice.Total;
                            await _invoiceTransactionCalculations.DeductAmountTransaction(invoice, amounToDeduct: Math.Abs(remaining));
                            invoice.InvoiceStep = InvoiceStep.Completed;
                        }
                        else
                        {
                            invoice.RemainingAmount = remaining;
                            invoice.PaidAmount = remaining > 0 ? invoice.ReferenceInvoice.PaidAmount : 0.00M;
                        }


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
}
