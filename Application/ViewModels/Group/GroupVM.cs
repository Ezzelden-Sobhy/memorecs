using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Application.ViewModels.Group;

public class GroupVM : EntityBase<int>
{

    [Required(ErrorMessage = "The {0} is required")]
    [Display(Name = "Partner")]
    public int PartnerId { get; set; }
    
    public string? CreatedById { get; set; }
    
    public string? UpdatedById { get; set; }
    
    public string? CreatedByName { get; set; }
    
    public string? UpdatedByName { get; set; }
    
    [Display(Name = "Name")]
    [Required(ErrorMessage = "The {0} is required")]
    public string? Name { get; set; }
    
    [Display(Name = "Quantity")]
    [Required(ErrorMessage = "The {0} is required")]
    [Range(1, int.MaxValue, ErrorMessage = "The {0} must be at least {1}")]
    public int? Quantity { get; set; }
    
    [Display(Name = "Time Limit")]
    [Required(ErrorMessage = "The {0} is required")]
    [Range(1, int.MaxValue, ErrorMessage = "The {0} must be at least {1}")]
    public int TimeLimit { get; set; }
}