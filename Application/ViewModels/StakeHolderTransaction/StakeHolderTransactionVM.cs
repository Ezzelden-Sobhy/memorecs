using Domain.Models.Base;
using Domain.Models.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.StakeHolderTransaction
{
    public class StakeHolderTransactionVM : EntityBase<int>
    {

        [Display(Name = "StakeHolders")]
        public string? StakeHolderId { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }
        public string? Reason { get; set; }
        public TransactionType Transactiontype { get; set; }
        public RequestStatus Status { get; set; }
        public string? UpdatedById { get; set; }
    }

}
