using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Domain.Models.Material;

public class MaterialCategory : EntityBase<int>,ILocalizedName
{
    public int? ParentMaterialCategoryId { get; set; }
    public string? ArName { get; set; }
    public string? EnName { get; set; }
    
    public string? Picture { get; set; }
    
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    public MaterialCategory? ParentMaterialCategory { get; set; }
    
    public ICollection<MaterialItem.MaterialItem>? MaterialItems { get; set; }
    
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
}