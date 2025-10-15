using Domain.Models.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.Invoices
{
    public class InvoicesFilter
    {
        [Display(Name = "Status")]
        public List<InvoiceStatus>? InvoiceStatus { get; set; }

        [Display(Name = "Step")]
        public List<InvoiceStep>? InvoiceStep { get; set; }

        [Display(Name = "Pay Type")]
        public List<InvoicePayType>? InvoicePayType { get; set; }

        [Display(Name = "Warehouses")]
        public List<int>? Warehouses { get; set; }
        public string? CreatedById { get; set; }
    }
}
