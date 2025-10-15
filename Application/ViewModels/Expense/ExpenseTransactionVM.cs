using Domain.Models.Constants;

namespace Application.ViewModels.Expense;

public class ExpenseTransactionVM
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Transactiontype { get; set; }
    public string? Reason { get; set; }

}
