using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Constants;

namespace Application.ViewModels.Treasury;

public class TreasuryTransactionVM : EntityBase<int>
{
    [Display(Name = "Created By")]
    public string? CreatedById { get; set; }
    
    [Display(Name = "Updated By")]
    public string? UpdatedById { get; set; }
    
    [Display(Name = "Warehouse Treasury")]
    [Required(ErrorMessage = "The {0} is required")]

    public int TreasuryId { get; set; }
    
    [Display(Name = "Warehouse")]
    public int? WarehouseId { get; set; }
    
    [Display(Name = "Invoice")]
    public int? InvoiceId { get; set; }
    
    [Display(Name = "Amount")]
    [Required(ErrorMessage = "The {0} is required")]
    [Range(1, double.MaxValue, ErrorMessage = "{0} must be greater than 0")]
    public decimal Amount { get; set; }
    
    [Display(Name = "Last Balance")]
    [DefaultValue(0)]
    public decimal LastBalance { get; set; }

    [Display(Name = "Transaction Type")]
    public TransactionType TreasuryTransactionType { get; set; }
    
    [Display(Name = "Transaction From")]
    public TreasuryTransactionFrom TreasuryTransactionFrom { get; set; }
}