using Domain.Models.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.InvoiceTransactions;

public class CreateInvoiceTransactionVM
{
    public int Id { get; set; }
    public string? CreatedById { get; set; }
    public int InvoiceId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }


    [UIHint("Textarea")]
    public string? Note { get; set; }
}
