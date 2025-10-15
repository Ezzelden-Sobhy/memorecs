using Domain.Models.Base;

namespace Application.ViewModels.Partner;

public class PartnerVM:EntityBase<int> 
{
    public int? LeadId { get; set; }
}