using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public partial class MedicalInfo {

    [DefaultValue(false)]
    [Display(Name = "Has Chronic Diseases")]
    public bool HasChronicDiseases { get; set; }
}


public  class MedicalInfoVM {

    [DefaultValue(false)]
    [Display(Name = "Has Chronic Diseases")]
    [Required(ErrorMessage = "This {0} field is required")]
    public bool HasChronicDiseases { get; set; }
}
