using Domain.Models.Base;
using Domain.Models.Constants;

namespace Domain.Models.StakeHolder
{
    public class StakeHolderTransaction : EntityBase<int>
    {
        public string? StakeHolderId { get; set; }
        public decimal? Amount { get; set; }
        public string? Reason { get; set; }
        public string? UpdatedById { get; set; }
        public ApplicationUser? UpdatedBy { get; set; }
        public ApplicationUser? StakeHolder { get; set; }
        public TransactionType Transactiontype { get; set; }
        public RequestStatus Status { get; set; }
    }


}
