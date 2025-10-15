using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Domain.Models.Language;

public class Language : EntityBase<int>, ILocalizedName {
    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Arabic Name")]
    public string ArName { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "English Name")]
    public string EnName { get; set; }
    
    
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
}


