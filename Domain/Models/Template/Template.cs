using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using Domain.Models.Material;
using Domain.Models.Material.MaterialItem;

namespace Domain.Models.Template;

public class Template : EntityBase<int> , ILocalizedName, ILocalizedDescription
{
    public int? MaterialCategoryId { get; set; }
    
    public int? MaterialItemId { get; set; }
    
    public string? CreatedById { get; set; }
    
    public string? UpdatedById { get; set; }

    public string? EnName { get; set; }
    
    public string? ArName { get; set; }
    
    public string? EnDescription { get; set; }
    
    public string? ArDescription { get; set; } 
    
    public string? EnContent { get; set; }
    
    public string? ArContent { get; set; } 
    
    public ApplicationUser? CreatedBy { get; set; }
    
    public  ApplicationUser? UpdatedBy { get; set; }
    
    public  MaterialCategory? MaterialCategory { get; set; }
    
    public  MaterialItem? MaterialItem { get; set; }
}