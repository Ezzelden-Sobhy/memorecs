using Domain.Models.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.Treasury;

public class CreateTransactionVM
{
    [Display(Name = "Amount")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    public decimal Amount { get; set; }

    [Display(Name = "Transaction Type")]
    public TransactionType Transactiontype { get; set; }

    [Display(Name = "Note")]
    public string? Note { get; set; }
    public string? CreatedById { get; set; }

}
