using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum RecordEditLimitationType
{
    [Display(Name = "Unlimited")]
    Unlimited,
    [Display(Name = "Limited")]
    Limited,
  
}
