using Domain.Models.Base;
using Domain.Models.Constants;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Expenses
{
    public class ExpenseVM : EntityBase<int>
    {

        [Display(Name = "Sales")]
        public string SaLesId { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }
        public string? Reason { get; set; }
        public TransactionType Transactiontype { get; set; }
        public RequestStatus Status { get; set; }
        public string? CreatedById { get; set; }
        public string? UpdatedById { get; set; }
    }
}
