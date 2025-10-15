using Domain.Models.Base;

namespace Domain.Models.Partner;

public class Partner : EntityBase<int>
{
    public int LeadId { get; set; }
    public Lead.Lead? Lead { get; set; }
}