using Domain.Models.Base;
using Domain.Models.Constants;

namespace Domain.Models.Expenses
{
    public class Expense : EntityBase<int>
    {

        public string? SaLesId { get; set; }
        public decimal? Amount { get; set; }
        public string? Reason { get; set; }
        public TransactionType Transactiontype { get; set; }
        public RequestStatus Status { get; set; }
        public string? CreatedById { get; set; }
        public string? UpdatedById { get; set; }
        public ApplicationUser? SaLes { get; set; }
        public ApplicationUser? CreatedBy { get; set; }
        public ApplicationUser? UpdatedBy { get; set; }
    }


    public enum Status
    {
        Pending,
        Approved,
        Canceled
    }


}
