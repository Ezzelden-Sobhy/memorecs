using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public partial class MediaInfo {

    [Display(Name ="Profile Picture")]
    [UIHint("PicUploader")]
    public string? ProfilePicture { get; set; }
    
    [Display(Name = "Residency Picture")]
    [UIHint("FileUploader")]
    public string? ResidencyPicture { get; set; }
    
    [Display(Name = "IBAN Image")]
    [UIHint("FileUploader")]
    public string? IBANImage { get; set; }
    
    [Display(Name = "CV File")]
    [UIHint("FileUploader")]
    public string? CVFile { get; set; }
}


public  class MediaInfoVM {

    [Display(Name ="Profile Picture")]
    [UIHint("PicUploader")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string ProfilePicture { get; set; }
    
    [Display(Name = "Residency Picture")]
    [UIHint("FileUploader")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string ResidencyPicture { get; set; }
    
    [Display(Name = "IBAN Image")]
    [UIHint("FileUploader")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string IBANImage { get; set; }
    
    [Display(Name = "CV File")]
    [UIHint("FileUploader")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string CVFile { get; set; }
}
