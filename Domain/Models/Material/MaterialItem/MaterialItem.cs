using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Domain.Models.Material.MaterialItem;

public class MaterialItem : EntityBase<int>, ILocalizedName
{
    public int MaterialCategoryId { get; set; }
    
    public string? ArName { get; set; }

    public string? EnName { get; set; }
    
    public string? Picture { get; set; }
    
    [Display(Name = "Audio")]
    [DefaultValue(false)]
    public bool Audio { get; set; }
    
    [Display(Name = "Video")]
    [DefaultValue(false)]
    public bool Video { get; set; }
    
    public MaterialCategory? MaterialCategory { get; set; }

    public ICollection<MaterialItemSubject.MaterialItemSubject>? MaterialItemSubjects { get; set; }
    
    
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
}