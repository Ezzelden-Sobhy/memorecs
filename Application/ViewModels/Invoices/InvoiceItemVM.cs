using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Constants;
using UoN.ExpressiveAnnotations.NetCore.Attributes;

namespace Application.ViewModels.Invoices;

public class InvoiceItemVM : EntityBase<int>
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

public class PrepareInvoiceItemAcceptAndDamageVM 
{
    public int Id { get; set; }
    public int WarehouseItemId { get; set; }
    public int Available { get; set; }

    public int InvoiceId { get; set; }
    
    public string? ProductName { get; set; }
    
    
    [DefaultValue(0)]
    [RequiredIf("InvoiceStatus == 4", ErrorMessage = "The {0} is required")]
    [Range(1, int.MaxValue, ErrorMessage = "{0} must be greater than 0")]
    public int? Accepted { get; set; }
    
    [DefaultValue(0)]
    [RequiredIf("InvoiceStatus == 5", ErrorMessage = "The {0} is required")]
    [Range(1, int.MaxValue, ErrorMessage = "{0} must be greater than 0")]
    public int? Damaged { get; set; }

    public InvoiceStatus InvoiceStatus { get; set; }

}