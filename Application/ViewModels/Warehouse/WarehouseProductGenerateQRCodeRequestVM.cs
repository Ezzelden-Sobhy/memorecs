using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Constants;

namespace Application.ViewModels.Warehouse;

public class WarehouseProductGenerateQRCodeRequestVM : EntityBase<int>
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }
    
    
    [Required(ErrorMessage = "The {0} is required")]
    [Display(Name = "Warehouse Item")]
    public int WarehouseItemId { get; set; }
    
    [Required(ErrorMessage = "The {0} is required")]
    [Display(Name = "Warehouse")]
    public int WarehouseId { get; set; }
    
    [Required(ErrorMessage = "The {0} is required")]
    [Display(Name = "Quantity")]
    [Range(1,int.MaxValue,ErrorMessage = "The {0} must be greater than 0")]
    public int Quantity { get; set; }
    
    [Display(Name = "Time Limit")]
    [Required(ErrorMessage = "The {0} is required")]
    [Range(1, int.MaxValue, ErrorMessage = "The {0} must be at least {1}")]
    public int TimeLimit { get; set; }
    

    
    [UIHint("Textarea")]
    public string? Message { get; set; }
    
    [Display(Name = "Request Status")]
    public RequestStatus RequestStatus { get; set; }

}