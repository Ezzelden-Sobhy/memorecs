using Domain.Models.Base;

namespace Domain.Models.Group;

public class Group : EntityBase<int>
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    public int PartnerId { get; set; }
    
    public string? Name { get; set; }
    
    public int? Quantity { get; set; }
    
    public int? TimeLimit { get; set; }
    
    public Partner.Partner? Partner { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
}