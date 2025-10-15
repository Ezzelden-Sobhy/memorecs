using Application.Attribute;
using Domain.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.Users;

public partial class UserInfoVM
{

    [Display(Name = "FullName")]
    public string? FullName { get; set; }

    [Display(Name = "First Name")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string FirstName { get; set; }

    [Display(Name = "Second Name")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string SecondName { get; set; }

    [Display(Name = "Third Name")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string ThirdName { get; set; }

    [Display(Name = "Last Name")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string LastName { get; set; }

    [Display(Name = "National ID")]
    [Required(ErrorMessage = "This {0} field is required")]
    [RegularExpression(@"^\d{14}$", ErrorMessage = "The National ID is not valid.")]
    public string NationalID { get; set; }

    [Display(Name = "Mobile")]
    [Required]
    [RegularExpression(@"^(\+?\d{11,17})$", ErrorMessage = "Invalid Mobile Number")]
    public string Mobile { get; set; }

    [Display(Name = "Picture")]
    [UIHint("PicUploader")]
    public string? Picture { get; set; }

    public UserType UserType { get; set; }

    [DefaultValue(false)]
    [Display(Name = "Enable Notification")]
    public bool EnableNotification { get; set; }

    [Display(Name = "Birth Day")]
    [BirthDay(ErrorMessage = "The date cannot be in the future.")]
    [UIHint("BirthDate")]
    public DateTime? BirthDay { get; set; }

    [Display(Name = "Gender")]
    public Gender? Gender { get; set; }

    public DeviceType DeviceType { get; set; }


    public string? GetFullName()
    {
        return $"{FirstName} {SecondName} {ThirdName} {LastName}";
    }
}


