using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public partial class OtherInfo {

    [Display(Name = "City")]
    public int? CityId { get; set; }
    
    [Display(Name = "Specialization")]
    public int? SpecializationId { get; set; }
    
    
    [Display(Name = "Qualification")]
    public int? QualificationId { get; set; }
    
    [Display(Name = "Clothing Size")]
    public int? ClothingSizeId { get; set; }
    
    
    [Display(Name = "Blood Type")]
    public int? BloodTypeId { get; set; }

    [DefaultValue(false)]
    public bool TermsAndCondition { get; set; }
    
    
    [DefaultValue(false)]
    public bool HasWorkedBefore { get; set; }
    
    public City.City? City { get; set; }
}



public partial class OtherInfoVM {

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "City")]
    public int CityId { get; set; }
    
    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Qualification")]
    public int QualificationId { get; set; }
    
    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Clothing Size")]
    public int ClothingSizeId { get; set; }
    
    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Specialization")]
    public int SpecializationId { get; set; }
    
    
    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Blood Type")]
    public int BloodTypeId { get; set; }

    [DefaultValue(false)]
    [Required(ErrorMessage = "This {0} field is required")]
    public bool TermsAndCondition { get; set; }
    
    [DefaultValue(false)]
    [Required(ErrorMessage = "This {0} field is required")]
    public bool HasWorkedBefore { get; set; }
    
}
