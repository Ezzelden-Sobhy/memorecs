using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Application.ViewModels.Language;


public class LanguageVM : EntityBase<int>, ILocalizedName {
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
    
    
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }
}

public class LanguageLightVM {
    
    public int Id { get; set; }
    public string Name { get; set; }
    
}
