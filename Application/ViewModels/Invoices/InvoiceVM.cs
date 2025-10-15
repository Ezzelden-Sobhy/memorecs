using Application.Attribute;
using Domain.Models.Base;
using Domain.Models.Constants;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using UoN.ExpressiveAnnotations.NetCore.Attributes;

namespace Application.ViewModels.Invoices;

public class InvoiceVM : EntityBase<int>
{
    [Display(Name = "Reference Invoice")]
    [RequiredIf("InvoiceStatus != 0 && InvoiceStatus != 1", ErrorMessage = "The {0} is required")]
    public int? ReferenceInvoiceId { get; set; }

    [Display(Name = "Reference Invoice Number")]
    public string? ReferenceInvoiceNumber { get; set; }
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }

    [Display(Name = "Created By")]

    public string? CreatedByName { get; set; }

    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }

    [Display(Name = "Partner")]
    [Required(ErrorMessage = "The {0} is required")]
    public int PartnerId { get; set; }

    [Display(Name = "Partner")]
    public string? PartnerName { get; set; }

    [Display(Name = "Warehouse")]
    [Required(ErrorMessage = "The {0} is required")]
    public int WarehouseId { get; set; }

    public string? WarehouseName { get; set; }

    [Display(Name = "Invoice Number")]
    public string? InvoiceNumber { get; set; }

    [Display(Name = "Delivery Date")]
    [UIHint("Date")]
    [FutureDate(ErrorMessage = "The date cannot be in the past.")]
    public DateTime DeliveryDate { get; set; }

    public ICollection<InvoiceItemVM>? Items { get; set; }

    [Display(Name = "Items Count")]
    public int? ItemsCount { get; set; }

    [Display(Name = "Reason For Return")]
    [UIHint("Textarea")]
    public string? ReasonForReturn { get; set; }

    [Display(Name = "Sub Total")]
    public decimal SubTotal { get; set; }

    [Display(Name = "Paid Amount")]
    public decimal PaidAmount { get; set; }

    [Display(Name = "Remaining Amount")]
    public decimal RemainingAmount { get; set; }

    [DefaultValue(0)]
    [Display(Name = "Discount")]
    public decimal Discount { get; set; }

    [Display(Name = "Total")]
    public decimal Total { get; set; }

    [Display(Name = "Note")]
    [UIHint("Textarea")]
    public string? Note { get; set; }

    [Display(Name = "Invoice Status")]
    public InvoiceStatus InvoiceStatus { get; set; }
    public InvoiceStep InvoiceStep { get; set; }

    [Display(Name = "Invoice Pay Type")]
    public InvoicePayType InvoicePayType { get; set; }
    public bool Closed { get; set; }
    public string? ItemsExcelModifications { get; set; }


    [Display(Name = "Master Card")]
    public bool Master { get; set; }

}