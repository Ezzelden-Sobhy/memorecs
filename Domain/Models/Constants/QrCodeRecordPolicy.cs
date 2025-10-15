using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum QrCodeRecordPolicy
{
    [Display(Name = "Single")]
    SingleOnly,
    [Display(Name = "Multi")]
    MultiOnly,
    [Display(Name = "Single Or Multi")]
    SingleOrMulti,
   
}
