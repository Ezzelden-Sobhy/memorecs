using Domain.Models.Constants;
using Domain.Models.Expenses;
using Domain.Models.Treasury;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Treasury
{
    public class ManageTreasuryFilter
    {
        public Domain.Models.Constants.TransactionType? TransactionType { get; set; }
        [Display(Name = "Date")]
        public string? Date { get; set; }
        [Display(Name = "Status")]

        public RequestStatus? Status { get; set; }
        [Display(Name = "TreasuryTransaction")]

        public TreasuryTransactionFrom? From { get; set; }
    }
}
