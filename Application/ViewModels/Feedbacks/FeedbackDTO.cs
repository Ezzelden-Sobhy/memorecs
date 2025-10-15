using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.Feedbacks;

public class FeedbackDTO
{
    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Name")]
    public string Name { get; set; }

    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
    public string Email { get; set; }

    [Display(Name = "Mobile")]
    [RegularExpression(@"^(\+?\d{11,17})$", ErrorMessage = "Invalid Mobile Number")]
    public string? Mobile { get; set; }

    [Display(Name = "Reason")]
    public string? Reason { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Message")]
    public string Message { get; set; }
}
