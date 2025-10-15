using Domain.Models.Constants;

namespace Application.ViewModels.Lead;

public class LeadStatusVM
{
    public int Count { get; set; }
    public LeadStatus LeadStatus { get; set; }
}

public class LeadSourceVM
{
    public int Count { get; set; }
    public LeadSource LeadSource { get; set; }
}