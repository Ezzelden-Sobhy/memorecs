namespace Application.ViewModels.InvoiceTransactions;

public class InvoicePaymentSummaryVM
{
    public int Id { get; set; }
    public string? InvoiceNumber { get; set; }
    public decimal RemainingAmount { get; set; }
    public decimal PaidAmount { get; set; }


}

public class InvoiceTransactionInfoVM : InvoicePaymentSummaryVM
{
    public IEnumerable<InvoiceTransactionTableVM> Transactions { get; set; }

}
