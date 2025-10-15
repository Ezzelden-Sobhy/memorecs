
using System.ComponentModel.DataAnnotations;


namespace Application.ViewModels.AccountViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Required")]
        [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
        [Display(Name = "Email")]
        public string Email { get; set; }
        public string StatusMessage { get; set; }
    }
}
