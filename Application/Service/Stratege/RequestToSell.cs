using Application.Service.Interface;
using Application.ViewModels.Invoices;
using Application.ViewModels.ReturnsVMs;
using AutoMapper;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Invoice;

namespace Application.Service.Stratege;

public class RequestToSell : IReturenItemsStrategy
{

    private readonly IRecordService _recordService;
    private readonly IManageStockService _manageStockService;
    private readonly IMapper _mapper;
    private readonly IInvoiceTransactionCalculations _invoiceTransactionCalculations;
    public RequestToSell(IRecordService recordService, IManageStockService manageStockService, IMapper mapper, IInvoiceTransactionCalculations invoiceTransactionCalculations)
    {
        _recordService = recordService;
        _manageStockService = manageStockService;
        _mapper = mapper;
        _invoiceTransactionCalculations = invoiceTransactionCalculations;
    }

    public async Task<ReturnItemsResult> Return(Invoice invoice, IEnumerable<ModifiedInvoiceExcelVM>? UpdatedQuantities)
    {
        var response = new ReturnItemsResult();

        try
        {

            var moveQr = await _recordService.MoveQrCodesToInvoice(invoice);
            if (!moveQr.Succeeded)
            {
                response.Succeeded = false;
                response.Error = moveQr.Error;
                return response;
            }

            invoice.CalculatePrice();

            await _manageStockService.UpdateSoldWarehouseItem(invoice.Id);

            invoice.InvoiceStep = invoice.InvoicePayType == InvoicePayType.Partially ? InvoiceStep.PartiallyCompleted : InvoiceStep.Completed;

            if (invoice.InvoicePayType == InvoicePayType.UpFront || invoice.InvoicePayType == InvoicePayType.Free)
                invoice.PaidAmount = invoice.Total;
            else if (invoice.InvoicePayType == InvoicePayType.Partially)
                invoice.RemainingAmount = invoice.Total;

            invoice.UpdatedOnUtc = Extantion.AddUtcTime();
            if (invoice.InvoicePayType == InvoicePayType.UpFront)
            {

                var invoiceTransactionVM = _mapper.Map<InvoiceTransactionVM>(invoice);
                invoiceTransactionVM.CreatedBy = invoice.UpdatedById;

                await _invoiceTransactionCalculations.AppendAmountTransaction(invoiceTransactionVM);
            }


            response.Succeeded = true;
            return response;

        }
        catch (Exception ex)
        {
            response.Succeeded = false;
            response.Error ??= "An error occured";

        }



        return response;
    }
}
