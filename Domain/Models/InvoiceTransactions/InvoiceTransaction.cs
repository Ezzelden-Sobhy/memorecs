using Domain.Models.Base;
using Domain.Models.Constants;

namespace Domain.Models.InvoiceTransactions;

public class InvoiceTransaction : EntityBase<int>
{
    public string CreatedById { get; set; }
    public int InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public string? Note { get; set; }
    public TransactionType Type { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public Invoice.Invoice? Invoice { get; set; }

}
