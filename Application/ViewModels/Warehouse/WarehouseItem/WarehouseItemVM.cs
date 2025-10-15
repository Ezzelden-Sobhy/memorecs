using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Application.ViewModels.Warehouse.WarehouseItem;

public class WarehouseItemVM : EntityBase<int>
{
    [Display(Name = "Product")]
    [Required(ErrorMessage = "The {0} is required")]
    public int ProductId { get; set; }
    
    [Display(Name = "Product")]
    public string? ProductName { get; set; }
    
    [Display(Name = "Time Limit")]
    public int TimeLimit { get; set; }
    
    [Display(Name = "Picture")]
    public string? ProductPicture { get; set; }
    
    [Display(Name = "Warehouse")]
    [Required(ErrorMessage = "The {0} is required")]
    public int WarehouseId { get; set; }
    
    public string? CreatedById { get; set; }
    
    public string? UpdatedById { get; set; }
      
    [DefaultValue(0)]
    public int Quantity { get; set; }
    
    [DefaultValue(0)]
    public int Available { get; set; }
    
    [DefaultValue(0)]
    public int Damaged { get; set; }
    [DefaultValue(0)]
    public int Reserved { get; set; }
    [DefaultValue(0)]
    public int Sold { get; set; }
    [DefaultValue(0)]
    public int Orders { get; set; }
    
    [DefaultValue(0)]
    [Display(Name = "Requests")]
    public int Requests { get; set; }
    
    [DefaultValue(0)]
    [Display(Name = "Approved Requests")]
    public int ApprovedRequests { get; set; }

    [DefaultValue(0)]
    [Display(Name = "Pending Requests")]
    public int PendingRequests { get; set; }
    
    [DefaultValue(0)]
    [Display(Name = "Canceled Requests")]
    public int CanceledRequests { get; set; }
    

    [DefaultValue(false)]
    [Display(Name = "Not Available")]
    public bool NotAvailable { get; set; }
    
    [UIHint("Textarea")]
    public string? Message { get; set; }
    
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }

}