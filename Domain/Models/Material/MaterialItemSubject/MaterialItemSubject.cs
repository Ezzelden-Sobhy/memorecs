using Domain.Models.Base;

namespace Domain.Models.Material.MaterialItemSubject;

public class MaterialItemSubject : EntityBase<int>
{
    public int MaterialItemId { get; set; }
    
    public int LanguageId { get; set; }
    
    public string? AudioSRC { get; set; }

    public string? VideoSRC { get; set; }
    
    public Language.Language? Language { get; set; }
    
    public MaterialItem.MaterialItem? MaterialItem { get; set; }

    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
}