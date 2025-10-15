using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Application.ViewModels.Warehouse;

public class WarehouseVM : EntityBase<int>
{
    [Display(Name = "Country")]
    [Required(ErrorMessage = "The {0} is required")]
    public int CountryId { get; set; }
    
    [Display(Name = "Country")]
    public string? CountryName { get; set; }
    
    [Display(Name = "City")]
    [Required(ErrorMessage = "The {0} is required")]
    public int CityId { get; set; }
    
    [Display(Name = "City")]
    public string? CityName { get; set; }

    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }
    
    [Display(Name = "Name")]
    [Required(ErrorMessage = "The {0} is required")]
    public string? Name { get; set; }
    
    [UIHint("Textarea")]
    public string? Address { get; set; }
    
    [UIHint("Location")]
    public string? Location { get; set; }
    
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
}