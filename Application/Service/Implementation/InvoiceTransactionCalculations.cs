using Application.Service.Interface;
using Application.ViewModels.Invoices;
using AutoMapper;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Invoice;

namespace Application.Service.Implementation
{
    public class InvoiceTransactionCalculations : IInvoiceTransactionCalculations
    {
        private readonly IMapper _mapper;

        private readonly IWarehouseTreasuryTransactionService _warehouseTreasuryTransactionService;
        private readonly ITreasuryTransactionService _treasuryTransactionService;
        private readonly IInvoiceTransactionService _invoiceTransactionService;
        public InvoiceTransactionCalculations(IMapper mapper, IWarehouseTreasuryTransactionService warehouseTreasuryTransactionService, ITreasuryTransactionService treasuryTransactionService, IInvoiceTransactionService invoiceTransactionService)
        {
            _mapper = mapper;
            _warehouseTreasuryTransactionService = warehouseTreasuryTransactionService;
            _treasuryTransactionService = treasuryTransactionService;
            _invoiceTransactionService = invoiceTransactionService;
        }


        public async Task DeductAmountTransaction(Invoice invoice, decimal amounToDeduct, bool fromPartialPay = false, string? note = null)
        {
            var deductTransaction = _mapper.Map<DeductTransactionVM>(invoice);
            deductTransaction.AmounToDeduct = -amounToDeduct;
            deductTransaction.Note = fromPartialPay ? note : $"User received {amounToDeduct} for an invoice of type {invoice.InvoiceStatus.DisplayName()}.";
            await _warehouseTreasuryTransactionService.DeductTransactionAsync(deductTransaction);
            await _treasuryTransactionService.DeductTransactionAsync(deductTransaction);
            await _invoiceTransactionService.DeductTransactionAsync(deductTransaction);

        }
        public async Task AppendAmountTransaction(InvoiceTransactionVM invoice)
        {
            bool credit = invoice.Status == InvoiceStatus.RequestToSell;
            string msg = credit ? "paid" : "received";

            var model = new ViewModels.InvoiceTransactions.CreateInvoiceTransactionVM
            {
                InvoiceId = invoice.InvoiceId,
                CreatedById = invoice.CreatedBy,
                Type = credit ? TransactionType.Credit : TransactionType.Debit,
                Amount = invoice.TotalPrice,
                Note = $"User {msg} {invoice.TotalPrice} for an invoice of type {invoice.Status.DisplayName()}.",
            };

            await _invoiceTransactionService.AddAsync(model);
            await _warehouseTreasuryTransactionService.AddUpfrontTransactionAsync(invoice);
            await _treasuryTransactionService.AddUpfrontTransactionAsync(invoice);
        }

    }
}
