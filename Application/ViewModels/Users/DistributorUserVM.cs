using System.ComponentModel.DataAnnotations;
using Domain.Models;

namespace Application.ViewModels.Users;

public class DistributorUserVM
{
    public string? Id { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [Display(Name = "Email")]
    public string Email { get; set; }

    public UserInfoVM? UserInfo { get; set; }
    public DistributorSettingVM? Distributor { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }

    public List<string> Role { get; set; } = new List<string>() { UserType.Distributor.ToString() };
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

}



public class EditDistributorUserVM
{
    public string? Id { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [Display(Name = "Email")]
    public string Email { get; set; }

    public UserInfoVM? UserInfo { get; set; }
    public DistributorSettingVM? Distributor { get; set; }

    [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string? ConfirmPassword { get; set; }

    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

}
