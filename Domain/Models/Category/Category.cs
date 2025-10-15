using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Domain.Models.Category;

public class Category : EntityBase<int>, ILocalizedName
{
    public string? UpdatedById { get; set; }
    
    public string? CreatedById { get; set; }
    
    public string? EnName { get; set; }
    
    public string? ArName { get; set; }
    
    public string? Picture { get; set; }
    
    public  ApplicationUser?  UpdatedBy { get; set; }
    public  ApplicationUser?  CreatedBy { get; set; }
}