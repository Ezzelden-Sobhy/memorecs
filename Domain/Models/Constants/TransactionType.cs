using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum TransactionType
{
    [Display(Name = "Debit")]
    Debit,// remove money
    [Display(Name = "Credit")]
    Credit // add money
}
