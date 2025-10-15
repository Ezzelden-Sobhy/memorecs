using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Application.ViewModels.Template;

public class TemplateVM : EntityBase<int>, ILocalizedName, ILocalizedDescription
{
    [Display(Name = "Material Category")]
    [Required(ErrorMessage ="The {0} is required")]
    public int MaterialCategoryId { get; set; }
    
    [Display(Name = "Material Category")]
    public string? MaterialCategoryName { get; set; }
    
    [Display(Name = "Material Item")]
    [Required(ErrorMessage ="The {0} is required")]
    public int MaterialItemId { get; set; }
      
    [Display(Name = "Material Item")]
    public string? MaterialItemName { get; set; }
    
    [Display(Name = "Created By")]
    public string? CreatedById { get; set; }
    
    [Display(Name = "Updated By")]
    public string? UpdatedById { get; set; }
    
    
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }

    
    [Display(Name = "English Name")]
    [Required(ErrorMessage ="The {0} is required")]
    public string EnName { get; set; }
    
    [Display(Name = "Arabic Name")]
    [Required(ErrorMessage ="The {0} is required")]
    public string ArName { get; set; }
    
    [Display(Name = "English Description")]
    [UIHint("Textarea")]
    public string? EnDescription { get; set; }
    
    [Display(Name = "Arabic Description")]
    [UIHint("Textarea")]
    public string? ArDescription { get; set; } 
    
    [Display(Name = "English Content")]
    [UIHint("Editor")]
    public string? EnContent { get; set; }
    
    [Display(Name = "Arabic Content")]
    [UIHint("Editor")]
    public string? ArContent { get; set; } 
}