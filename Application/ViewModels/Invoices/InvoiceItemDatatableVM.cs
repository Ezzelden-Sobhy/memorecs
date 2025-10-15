using Domain.Models.Base;
using Domain.Models.Constants;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using UoN.ExpressiveAnnotations.NetCore.Attributes;

namespace Application.ViewModels.Invoices;

public class InvoiceItemDatatableVM : EntityBase<int>
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }

    public string? CreatedByName { get; set; }
    public string? UpdatedByName { get; set; }

    public int WarehouseItemId { get; set; }

    [Display(Name = "Product Price")]
    [Required(ErrorMessage = "{0} is required")]
    public int ProductPriceId { get; set; }

    public int InvoiceId { get; set; }

    [DefaultValue(0)]
    public int Available { get; set; }

    public string? ProductName { get; set; }

    [DefaultValue(0)]
    public decimal UnitPrice { get; set; }

    [DefaultValue(0)]
    [RequiredIf("InvoiceStatus == 4 && InvoiceStatus == 6", ErrorMessage = "The {0} is required")]
    public int? Accepted { get; set; }

    [DefaultValue(0)]
    [RequiredIf("InvoiceStatus == 5 && InvoiceStatus == 6", ErrorMessage = "The {0} is required")]
    public int? Damaged { get; set; }


    [Range(1, int.MaxValue, ErrorMessage = "{0} must be greater than 0")]
    [Display(Name = "Quantity")]
    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }

    public InvoiceStatus InvoiceStatus { get; set; }

}