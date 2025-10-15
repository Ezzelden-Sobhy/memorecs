using Domain.Models.Constants;

namespace Application.ViewModels.Invoices;

public class InvoiceTransactionVM
{
    public int InvoiceId { get; set; }
    public int WarehouseId { get; set; }
    public InvoiceStatus Status { get; set; }
    public InvoicePayType PayType { get; set; }
    public TransactionType TreasuryType { get; set; }
    public decimal TotalPrice { get; set; }
    public string CreatedBy { get; set; }
    public string? Note { get; set; }
    public decimal PaidAmount { get; set; }

}
