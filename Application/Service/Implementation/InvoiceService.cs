using Application.Service.Helpers;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Charts;
using Application.ViewModels.Invoices;
using Application.ViewModels.InvoiceTransactions;
using Application.ViewModels.Record;
using Application.ViewModels.ReturnsVMs;
using AutoMapper;
using Data.Services.Factory;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Invoice;
using Domain.Models.InvoiceTransactions;
using Domain.Models.Record;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Globalization;

namespace Application.Service.Implementation
{
    public class InvoiceService : ServiceBase<Invoice>, IInvoiceService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly IStatusOfReturnedItemsFactory _statusOfReturnedItemsFactory;
        private readonly IWarehouseItemService _warehouseItemService;
        private readonly IInvoiceTransactionCalculations _invoiceTransactionCalculations;
        private readonly IWarehouseTreasuryTransactionService _warehouseTreasuryTransactionService;
        private readonly ITreasuryTransactionService _treasuryTransactionService;

        public InvoiceService(IMapper mapper, UnitOfWork uoW, IStatusOfReturnedItemsFactory statusOfReturnedItemsFactory, IWarehouseItemService warehouseItemService, IInvoiceTransactionCalculations invoiceTransactionCalculations, IWarehouseTreasuryTransactionService warehouseTreasuryTransactionService, ITreasuryTransactionService treasuryTransactionService)
        {
            _mapper = mapper;
            _UoW = uoW;
            _statusOfReturnedItemsFactory = statusOfReturnedItemsFactory;
            _warehouseItemService = warehouseItemService;
            _invoiceTransactionCalculations = invoiceTransactionCalculations;
            _warehouseTreasuryTransactionService = warehouseTreasuryTransactionService;
            _treasuryTransactionService = treasuryTransactionService;
        }

        public async Task<(bool, int)> AddAsync(InvoiceVM InvoiceVM)
        {
            try
            {
                var Invoice = _mapper.Map<Invoice>(InvoiceVM);
                Invoice.InvoiceNumber = $"{InvoiceVM.PartnerId}{InvoiceVM.WarehouseId}{Extantion.AddUtcTime():yyMMddHHmmss}";
                await _UoW.InvoiceRepository.AddAsync(Invoice);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    if (InvoiceVM.InvoiceStatus != InvoiceStatus.RequestToSell && InvoiceVM.InvoiceStatus != InvoiceStatus.Completed)
                    {
                        var referenceInvoice = await _UoW.InvoiceRepository.GetQuery().Where(e => e.Id == InvoiceVM.ReferenceInvoiceId && !e.Closed)
                            .Include(e => e.InvoiceTransactions.Where(s => !s.Deleted))
                            .Include(e => e.Items.Where(s => !s.Deleted))
                            .ThenInclude(e => e.InvoiceItemWithRecords.Where(s => !s.Deleted))
                            .AsNoTracking()
                            .FirstOrDefaultAsync();

                        if (referenceInvoice != null)
                        {
                            if (Invoice.InvoicePayType == InvoicePayType.Partially)
                            {
                                Invoice.InvoiceTransactions = _mapper.Map<ICollection<InvoiceTransaction>?>(referenceInvoice.InvoiceTransactions);

                            }


                            if (referenceInvoice.Items != null && referenceInvoice.Items.Any())
                            {

                                var newInvoiceItems = referenceInvoice.Items.Select(e => new InvoiceItem()
                                {
                                    InvoiceId = Invoice.Id,
                                    CreatedById = InvoiceVM.CreatedById,
                                    UpdatedById = InvoiceVM.UpdatedById,
                                    CreatedOnUtc = InvoiceVM.CreatedOnUtc,
                                    UpdatedOnUtc = InvoiceVM.UpdatedOnUtc,
                                    WarehouseItemId = e.WarehouseItemId,
                                    ProductPriceId = e.ProductPriceId,
                                    ProductName = e.ProductName,
                                    UnitPrice = e.UnitPrice,
                                    Quantity = e.Quantity,
                                    Available = e.Available,
                                    TotalPrice = e.TotalPrice,
                                    Accepted = e.Accepted,
                                    Damaged = e.Damaged,
                                    InvoiceItemWithRecords = e.InvoiceItemWithRecords != null && e.InvoiceItemWithRecords.Any() ?
                                     e.InvoiceItemWithRecords.Select(c => new InvoiceItemWithRecord
                                     {
                                         CreatedById = InvoiceVM.CreatedById,
                                         UpdatedById = InvoiceVM.UpdatedById,
                                         CreatedOnUtc = InvoiceVM.CreatedOnUtc,
                                         UpdatedOnUtc = InvoiceVM.UpdatedOnUtc,
                                         RecordId = c.RecordId

                                     }).ToList()

                                    : new List<InvoiceItemWithRecord>()
                                });

                                await _UoW.InvoiceItemRepository.AddRangeAsync(newInvoiceItems);

                                var totalPrice = referenceInvoice.Items.Sum(c => (c.Available * c.UnitPrice));
                                Invoice.SubTotal += totalPrice;
                                var total = Invoice.SubTotal - Invoice.Discount;
                                Invoice.Total = total > 0 ? total : 0;
                                Invoice.RemainingAmount = referenceInvoice.RemainingAmount;
                                Invoice.PaidAmount = referenceInvoice.PaidAmount;
                                _UoW.InvoiceRepository.Update(Invoice);
                                await _UoW.SaveChangesAsync(false);
                            }

                        }

                    }
                    PushLog($"Invoice {InvoiceVM.InvoiceNumber} has been created");
                    return (true, Invoice.Id);
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.CreationFailed));

            return (false, 0);

        }

        public async Task<(bool, int)> UpdateAsync(InvoiceVM InvoiceVM)
        {

            try
            {
                var Invoice = _mapper.Map<Invoice>(InvoiceVM);
                _UoW.InvoiceRepository.Update(Invoice);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog($"Invoice {InvoiceVM.InvoiceNumber} has been updated");
                    return (true, Invoice.Id);
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return (false, 0);
        }

        public async Task<ReturnItemsResult> ConfirmInvoice(ConfirmInvoiceVM model, string currentUserId)
        {
            var response = new ReturnItemsResult();
            try
            {
                var query = _UoW.InvoiceRepository.GetQuery(WriteContext: true);
                var invoice = await query.Where(predicate: e => e.Id == model.Id)
                    .Include(e => e.Items.Where(i => !i.Deleted))
                    .Include(e => e.ReferenceInvoice).FirstOrDefaultAsync();
                if (invoice is { Items.Count: > 0 })
                {

                    var executionStrategy = _UoW.StartExecutionStrategy();
                    await executionStrategy.ExecuteAsync(
                          async () =>
                          {
                              using var transaction = _UoW.BeginTransaction();
                              try
                              {

                                  invoice.UpdatedById = currentUserId;
                                  response = await ReturnItemsAsync(invoice, model.UpdatedQuantities);
                                  if (!response.Succeeded)
                                      return response;

                                  _UoW.InvoiceRepository.Update(invoice);
                                  if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                                  {
                                      PushLog($"Invoice {invoice.InvoiceNumber} has been confirmed");
                                      transaction.Commit();
                                      return response;
                                  }
                              }
                              catch (Exception ex)
                              {
                              }
                              return response;

                          });

                    if (response.Succeeded)
                    {
                        var referenceInvoice = await _UoW.InvoiceRepository.GetQuery().Where(e => e.Id == invoice.ReferenceInvoiceId && !e.Closed)
                            .FirstOrDefaultAsync();
                        if (referenceInvoice != null)
                        {
                            referenceInvoice.Closed = true;
                            await _UoW.SaveChangesAsync(false);
                            return response;
                        }
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return new ReturnItemsResult { Succeeded = false, Error = response.Error ?? "An error occured" };

        }


        public async Task<(bool Succeeded, string? Error)> PublishInvoice(int invoiceId, string currentUserId)
        {
            try
            {
                var invoiceDetails = await GetInvoiceAsync(invoiceId);
                if (invoiceDetails is { ItemsCount: > 0 })
                {
                    var invoice = await _UoW.InvoiceRepository.GetByIdAsync(invoiceId);
                    invoice.InvoiceStep = InvoiceStep.Published;
                    invoice.UpdatedOnUtc = Extantion.AddUtcTime();
                    invoice.UpdatedById = currentUserId;
                    _UoW.InvoiceRepository.Update(invoice);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        _UoW.InvoiceRepository.DetachEntity(invoice);
                        PushLog($"Invoice {invoice.InvoiceNumber} has been published");
                        return (true, null);
                    }
                }
                else
                    return (false, "This invoice doesn't have items yet");

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return (false, "An error occurred");

        }


        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var city = await _UoW.InvoiceRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.Deleted = true;
                    city.UpdatedById = currentUserId;
                    _UoW.InvoiceRepository.Update(city);

                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return true;
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.InvoiceRepository.Any(e => e.Id == id && e.Hidden != true);
        }

        public async Task<bool> InvoiceHasChildAsync(int id)
        {
            return await _UoW.InvoiceRepository.Any(e => e.ReferenceInvoiceId == id && e.Hidden != true);
        }

        public async Task<int> GetCountAsync()
        {
            return await _UoW.InvoiceRepository.GetQuery().AsNoTracking().Select(c => c.Id).CountAsync();
        }

        public async Task<int> GetCompletedCountAsync()
        {
            return await _UoW.InvoiceRepository.GetQuery().AsNoTracking().Where(e => e.InvoiceStep == InvoiceStep.Completed).Select(c => c.Id).CountAsync();
        }


        public async Task<InvoiceVM?> GetInvoiceAsync(int id, bool hidden = false)
        {
            return await _UoW.InvoiceRepository.GetFirstProjectionAsync<InvoiceVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }

        public async Task<InvoiceTransactionVM?> GetInvoiceTransactionVMAsync(int id)
        {
            return await _UoW.InvoiceRepository.GetFirstProjectionAsync<InvoiceTransactionVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id);
        }

        public async Task<IEnumerable<SelectListItem>> GetReferenceInvoicesSelectListAsync(InvoicePayType invoicePayType, int? currentInvoiceId = null, int? partnerId = null, int? selectedId = null, int? WarehouseId = null, string? createdBy = null)
        {
            var parentList = await _UoW.InvoiceRepository.GetQuery().Where(e =>
            e.InvoicePayType == invoicePayType
            && (createdBy == null || e.CreatedById == createdBy)
            && (partnerId == null || e.PartnerId == partnerId)
            && (WarehouseId == null || e.WarehouseId == WarehouseId)
            && !e.Closed && !e.Deleted
            && e.ReferenceInvoiceId != null
            && e.InvoiceStep != InvoiceStep.Canceled).Select(p => p.ReferenceInvoiceId).ToListAsync();

            var invoices = await _UoW.InvoiceRepository.GetProjectionAsync<KeyValueVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => !parentList.Contains(e.Id)
                && e.InvoicePayType == invoicePayType
                && (createdBy == null || e.CreatedById == createdBy)
                && (e.InvoiceStep == InvoiceStep.Completed || e.InvoiceStep == InvoiceStep.PartiallyCompleted)
                && e.InvoiceStatus != InvoiceStatus.ReturnUnwanted
                && e.InvoiceStatus != InvoiceStatus.ReturnDamaged
                && (partnerId == null || e.PartnerId == partnerId.Value)
                && (WarehouseId == null || e.WarehouseId == WarehouseId.Value)
                && (currentInvoiceId == null || e.Id != currentInvoiceId.Value)
                && !e.Closed);

            return new SelectList(invoices, "Id", "Name", selectedId);
        }

        public async Task<IEnumerable<InvoiceVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.InvoiceRepository.GetProjectionAsync<InvoiceVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }
        public async Task<byte[]> GenerateExcelForInvoiceItemsModifications(int invoiceReferenceId, InvoiceStatus status)
        {
            List<InvoiceItemWithRecord> invoiceItemWithRecords = await _UoW.InvoiceItemWithRecordRepository
                .GetQuery()
                .AsNoTracking()
                .Where(c => c.InvoiceItem.InvoiceId == invoiceReferenceId)
                .Include(c => c.InvoiceItem.ProductPrice)
                .Include(c => c.InvoiceItem.ProductPrice.Product)
                .ToListAsync();

            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Sheet1");

                var headers = new List<string>
                {
                    "Id",
                    "Status",
                    "Name"
                };

                var (itemStatusList, selectedItem) = HelperMethods.GetInvoiceItemStatusByInvoiceStatus(status);

                int row = 1;

                for (var i = 0; i < headers.Count; i++)
                {
                    worksheet.Cells[row, i + 1].Value = headers[i];
                }

                foreach (var invoiceItemWithRecord in invoiceItemWithRecords)
                {
                    row++;
                    worksheet.Cells[row, 1].Value = invoiceItemWithRecord.Id;

                    var invoiceItemsStatusDropdownRange = worksheet.Cells[row, headers.IndexOf("Status") + 1, row, headers.IndexOf("Status") + 1].Address;

                    var invoiceItemsStatusValidation = worksheet.DataValidations.AddListValidation(invoiceItemsStatusDropdownRange);
                    invoiceItemsStatusValidation.Formula.Values.Add(string.Join(",", itemStatusList));


                    worksheet.Cells[row, 2].Value = selectedItem;
                    worksheet.Cells[row, 3].Value = $"{invoiceItemWithRecord.InvoiceItem?.ProductPrice?.Product?.EnName} - {invoiceItemWithRecord.InvoiceItem?.ProductPrice?.Name}";

                }

                worksheet.Cells["1:1"].AutoFitColumns();
                return package.GetAsByteArray();
            }
        }
        public async Task<bool> UploadModifiedRecordsAsync(UploadModifiedRecords model)
        {
            try
            {

                var invoice = await _UoW.InvoiceRepository.GetQuery().Where(c => c.Id == model.Id).FirstOrDefaultAsync();
                if (invoice != null)
                {
                    invoice.ItemsExcelModifications = model.ItemsExcelModifications;
                    _UoW.InvoiceRepository.Update(invoice);
                    await _UoW.SaveChangesAsync(false);
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            return false;
        }

        public async Task<string?> GetInvoiceNumberAsync(int id)
        {
            return await _UoW.InvoiceRepository.GetQuery().Where(c => c.Id == id).Select(c => c.InvoiceNumber).FirstOrDefaultAsync();
        }

        private async Task<ReturnItemsResult> ReturnItemsAsync(Invoice invoice, IEnumerable<ModifiedInvoiceExcelVM>? UpdatedQuantities)
        {
            var result = new ReturnItemsResult();
            try
            {

                var returnItemsStrategy = _statusOfReturnedItemsFactory.Create(invoice.InvoiceStatus);

                if (returnItemsStrategy == null)
                {
                    result.Error = "Invalid invoice Status";
                    return result;
                }
                result = await returnItemsStrategy.Return(invoice, UpdatedQuantities);

                return result;
            }
            catch (Exception ex)
            {

                result.Error = "An error occurred";
            }

            return result;
        }


        public async Task<List<BarChart<int>>> GetTotalOrdersPerMonth(DateTime startDate, DateTime endDate)
        {
            var result = new List<BarChart<int>>();

            var months = DateTimeFormatInfo.CurrentInfo.MonthNames.Where(c => !string.IsNullOrWhiteSpace(c));

            var ordersPerMonth = await _UoW.InvoiceRepository
                .GetQuery()
                .AsNoTracking()
                .Where(c => c.InvoiceStep == InvoiceStep.Completed && c.CreatedOnUtc.Date >= startDate.Date && c.CreatedOnUtc.Date <= endDate.Date)
                .GroupBy(c => c.CreatedOnUtc.Date.Month).Select(c => new
                {
                    Month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(c.Key),
                    OrdersCount = c.Count()
                }).ToListAsync();


            foreach (var month in months)
            {
                var ordersCount = ordersPerMonth.Where(c => c.Month == month).Select(c => c.OrdersCount).FirstOrDefault();

                result.Add(new BarChart<int> { Month = month, Data = ordersCount });
            }

            return result;
        }


        public async Task<List<BarChart<int>>> GetTotalActivePartner(DateTime startDate, DateTime endDate)
        {
            var result = new List<BarChart<int>>();

            var months = DateTimeFormatInfo.CurrentInfo.MonthNames.Where(c => !string.IsNullOrWhiteSpace(c));

            var ordersPerMonth = await _UoW.InvoiceRepository
                .GetQuery()
                .AsNoTracking()
                .Where(c => c.InvoiceStep == InvoiceStep.Completed && c.CreatedOnUtc.Date >= startDate.Date && c.CreatedOnUtc.Date <= endDate.Date)
                .GroupBy(c => new { c.CreatedOnUtc.Date.Month, c.PartnerId }).Select(c => new
                {
                    Month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(c.Key.Month),
                    OrdersCount = c.Count()
                }).ToListAsync();


            foreach (var month in months)
            {
                var ordersCount = ordersPerMonth.Where(c => c.Month == month).Select(c => c.OrdersCount).FirstOrDefault();

                result.Add(new BarChart<int> { Month = month, Data = ordersCount });
            }

            return result;
        }

        public async Task<JqueryDataTablesPagedResults<InvoiceDatatableVM>> GetDatatableAsync(JqueryDataTablesParameters table, InvoicesFilter filter, string? createdBy = null)
        {
            try
            {

                return await _UoW.InvoiceRepository.GetDataTableProjectionAsync<InvoiceDatatableVM>(
                     query: query => query.Where(c => !c.Deleted
                     && (createdBy == null || c.CreatedById == createdBy)
                     && (filter.CreatedById == null || c.CreatedById == filter.CreatedById)
                     && (filter.Warehouses == null || filter.Warehouses.Count == 0 || filter.Warehouses.Contains(c.WarehouseId))
                     && (filter.InvoiceStep == null || filter.InvoiceStep.Count == 0 || filter.InvoiceStep.Contains(c.InvoiceStep))
                     && (filter.InvoiceStatus == null || filter.InvoiceStatus.Count == 0 || filter.InvoiceStatus.Contains(c.InvoiceStatus))
                     && (filter.InvoicePayType == null || filter.InvoicePayType.Count == 0 || filter.InvoicePayType.Contains(c.InvoicePayType))
                     && !c.Hidden)
                     .AsNoTracking(),
                     table: table,
                     config: _mapper.ConfigurationProvider);
            }
            catch (Exception ex)
            {

            }
            return null;
        }

        public async Task<(bool Succeeded, string? Error)> CancelInvoice(int invoiceId, string currentUserId)
        {
            try
            {
                var invoice = await _UoW.InvoiceRepository.GetQuery(true)
                    .Where(c => c.Id == invoiceId)
                    .Include(c => c.Items.Where(s => !s.Deleted))
                    .FirstOrDefaultAsync();

                if (invoice != null)
                {
                    if (invoice.InvoiceStatus == InvoiceStatus.RequestToSell && invoice.Items?.Count > 0)
                    {
                        var warehouseItemsIds = invoice.Items.Select(c => c.WarehouseItemId).Distinct().ToList();
                        if (warehouseItemsIds?.Count > 0)
                        {
                            var warehouseItems = await _warehouseItemService.GetAllAsync(warehouseItemsIds);
                            var itemWithQuantity = invoice.Items.GroupBy(c => c.WarehouseItemId).Select(c => new { WarehouseItemId = c.Key, Quantity = c.Sum(s => s.Quantity) }).ToList();
                            if (itemWithQuantity?.Count > 0)
                            {
                                foreach (var item in itemWithQuantity)
                                {
                                    var warehouseItem = warehouseItems.FirstOrDefault(c => c.Id == item.WarehouseItemId);
                                    if (warehouseItem != null)
                                    {
                                        warehouseItem.Reserved -= item.Quantity;
                                        warehouseItem.Available += item.Quantity;

                                        if (warehouseItem.Product != null)
                                        {
                                            warehouseItem.Product.Reserved -= item.Quantity;
                                            warehouseItem.Product.Available += item.Quantity;
                                        }

                                        if (warehouseItem.Warehouse != null)
                                        {
                                            warehouseItem.Warehouse.Reserved -= item.Quantity;
                                            warehouseItem.Warehouse.Available += item.Quantity;
                                        }
                                    }
                                }

                            }

                        }

                    }
                    invoice.InvoiceStep = InvoiceStep.Canceled;
                    invoice.UpdatedOnUtc = Extantion.AddUtcTime();
                    invoice.UpdatedById = currentUserId;
                    _UoW.InvoiceRepository.Update(invoice);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        _UoW.InvoiceRepository.DetachEntity(invoice);
                        PushLog($"Invoice {invoice.InvoiceNumber} has been canceled");
                        return (true, null);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return (false, "An error occurred");

        }

        public async Task<int> GetPublishedCountAsync()
        {
            return await _UoW.InvoiceRepository.GetQuery().AsNoTracking().Where(e => e.InvoiceStep == InvoiceStep.Published).Select(c => c.Id).CountAsync();
        }
        public async Task<int> GetCanceledCountAsync()
        {
            return await _UoW.InvoiceRepository.GetQuery().AsNoTracking().Where(e => e.InvoiceStep == InvoiceStep.Canceled).Select(c => c.Id).CountAsync();
        }

        public async Task<InvoiceTransactionInfoVM?> GetInvoiceTransactionInfoVM(int id)
        {
            return await _UoW.InvoiceRepository.GetFirstProjectionAsync<InvoiceTransactionInfoVM>(config: _mapper.ConfigurationProvider,
                 predicate: e => e.Id == id);
        }
        public async Task<InvoiceForPayVM?> GetInvoiceForPayVM(int id)
        {
            return await _UoW.InvoiceRepository.GetFirstProjectionAsync<InvoiceForPayVM>(config: _mapper.ConfigurationProvider,
                 predicate: e => e.Id == id);
        }

        public async Task<(bool Succeeded, string? Error)> PayPartialInvoiceAsync(InvoiceForPayVM invoiceForPay)
        {
            bool result = false;
            try
            {
                var invoice = await _UoW.InvoiceRepository.GetQuery(true).Where(c => c.Id == invoiceForPay.Id).FirstOrDefaultAsync();
                if (invoice != null)
                {
                    var invocieTransaction = _mapper.Map<InvoiceTransaction>(invoiceForPay);

                    var totalPaid = invoice.PaidAmount;
                    var requiredTotalPrice = invoice.Total;

                    if (totalPaid == 0 && invoiceForPay.Type == TransactionType.Debit)
                        return (false, "There is no amount paid before");

                    if ((invoiceForPay.PaidAmount + totalPaid) > requiredTotalPrice && invoiceForPay.Type == TransactionType.Credit)
                        return (false, "Paid amount bigger than the total price");

                    if ((totalPaid - invoiceForPay.PaidAmount) < 0 && invoiceForPay.Type == TransactionType.Debit)
                        return (false, "Paid amount bigger than the total paid amount");


                    var amount = invoiceForPay.Type == TransactionType.Credit ? invoiceForPay.PaidAmount : -invoiceForPay.PaidAmount;

                    if (invoice.Total > invoice.PaidAmount)
                    {
                        var executionStrategy = _UoW.StartExecutionStrategy();
                        await executionStrategy.ExecuteAsync(
                              async () =>
                              {
                                  using var transaction = _UoW.BeginTransaction();
                                  try
                                  {

                                      invoice.RemainingAmount -= amount;

                                      if (invoice.RemainingAmount < 0)
                                          invoice.RemainingAmount = 0.00M;

                                      invoice.PaidAmount += amount;

                                      if (invoice.Total <= invoice.PaidAmount)
                                          invoice.InvoiceStep = InvoiceStep.Completed;

                                      _UoW.InvoiceRepository.Update(invoice);
                                      if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                                      {
                                          if (invoiceForPay.Type == TransactionType.Debit)
                                          {
                                              await _invoiceTransactionCalculations.DeductAmountTransaction(invoice, amounToDeduct: Math.Abs(amount), true, invoiceForPay.Note);
                                          }
                                          else if (invoiceForPay.Type == TransactionType.Credit)
                                          {
                                              await _UoW.invoiceTransactionRepository.AddAsync(invocieTransaction);
                                              await _UoW.SaveChangesAsync(isTransaction: false);
                                              var invoiceTransactionVM = new InvoiceTransactionVM
                                              {
                                                  InvoiceId = invocieTransaction.InvoiceId,
                                                  WarehouseId = invoice.WarehouseId,
                                                  Status = invoice.InvoiceStatus,
                                                  PayType = invoice.InvoicePayType,
                                                  TreasuryType = invoiceForPay.Type,
                                                  TotalPrice = invoiceForPay.PaidAmount,
                                                  CreatedBy = invocieTransaction.CreatedById,
                                                  Note = invocieTransaction.Note,
                                                  PaidAmount = invoiceForPay.PaidAmount,
                                              };
                                              await _warehouseTreasuryTransactionService.AddPartiallyTransactionAsync(invoiceTransactionVM);
                                              await _treasuryTransactionService.AddPartiallyTransactionAsync(invoiceTransactionVM);
                                          }
                                          PushLog(Message(CommandResultType.UpdateSuccess));
                                          transaction.Commit();
                                          result = true;

                                      }
                                  }
                                  catch (Exception ex)
                                  {
                                  }
                                  return (false, "An error occurred");


                              });




                    }

                }


            }
            catch (Exception ex)
            {

            }
            if (result)
                return (result, null);

            PushLog(Message(CommandResultType.UpdateFailed));

            return (result, "An error occurred");
        }

        public async Task<InvoicePaymentSummaryVM?> GetInvoicePaymentSummaryVM(int id)
        {
            return await _UoW.InvoiceRepository.GetFirstProjectionAsync<InvoicePaymentSummaryVM>(config: _mapper.ConfigurationProvider,
                 predicate: e => e.Id == id);
        }
    }
}