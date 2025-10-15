namespace Application.ViewModels.InvoiceTransactions;

public class InvoiceTransactionTableVM
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }

    public string CreatedBy { get; set; }
    public decimal Amount { get; set; }
    public string? Note { get; set; }
    public string? Type { get; set; }
    public DateTime CreatedOnUtc{ get; set; }
}
