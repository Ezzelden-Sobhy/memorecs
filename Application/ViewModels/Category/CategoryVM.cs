using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Application.ViewModels.Category;

public class CategoryVM : EntityBase<int> , ILocalizedName
{
    public string? UpdatedById { get; set; }
    
    public string? CreatedById { get; set; }
    
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }
    
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    
    [Display(Name = "English Name")]
    [Required(ErrorMessage = "{0} is required")]
    public string? EnName { get; set; }
    
    [Display(Name = "Arabic Name")]
    [Required(ErrorMessage = "{0} is required")]
    public string? ArName { get; set; }
    
    [Display(Name = "Picture")]
    [UIHint("PicUploader")]
    public string? Picture { get; set; }
}