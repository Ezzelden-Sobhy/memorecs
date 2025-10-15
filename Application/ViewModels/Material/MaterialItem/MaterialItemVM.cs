using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Application.ViewModels.Material.MaterialItem;

public class MaterialItemVM : EntityBase<int>, ILocalizedName
{
    
    [Display(Name = "Material Category")]
    public int? MaterialCategoryId { get; set; }
    
    [Display(Name ="Material Category")]
    public string? MaterialCategoryName { get; set; }
    
    [Display(Name = "Arabic Name")]
    [Required(ErrorMessage = "The {0} is required")]
    public string ArName { get; set; }

    [Display(Name = "English Name")]
    [Required(ErrorMessage = "The {0} is required")]
    public string EnName { get; set; }
    
    [Display(Name = "Audio")]
    public bool Audio { get; set; }
    
    [Display(Name = "Video")]
    public bool Video { get; set; }

    [Display(Name = "Picture")]
    [UIHint("PicUploader")]
    public string? Picture { get; set; }
    
    
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }
    
}