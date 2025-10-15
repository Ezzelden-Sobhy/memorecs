using Domain.Models.Constants;

namespace Application.ViewModels.Invoices;

public class InvoiceForPayVM
{
    public int Id { get; set; }
    public decimal PaidAmount { get; set; }
    public TransactionType Type { get; set; }
    public string? Note { get; set; }
    public string? CreatedById { get; set; }
}
