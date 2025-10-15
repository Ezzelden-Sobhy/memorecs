using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.ManageUser;

public partial class UserInfo
{

    [Display(Name = "Nationality")]
    public int? NationalityId { get; set; }

    [Display(Name = "FullName")]
    public string? FullName { get; set; }

    [Display(Name = "First Name")]
    public string? FirstName { get; set; }

    [Display(Name = "Second Name")]
    public string? SecondName { get; set; }

    [Display(Name = "Third Name")]
    public string? ThirdName { get; set; }

    [Display(Name = "Last Name")]
    public string? LastName { get; set; }

    [Display(Name = "National ID")]
    public string? NationalID { get; set; }

    [Display(Name = "Mobile")]
    [RegularExpression(@"^(\+?\d{11,17})$", ErrorMessage = "Invalid Mobile Number")]
    public string? Mobile { get; set; }

    [Display(Name = "Picture")]
    [UIHint("PicUploader")]
    public string? Picture { get; set; }

    public UserType UserType { get; set; }

    [DefaultValue(false)]
    [Display(Name = "Enable Notification")]
    public bool EnableNotification { get; set; }


    [Display(Name = "Birth Day")]
    public DateTime? BirthDay { get; set; }

    [Display(Name = "Gender")]
    public Gender? Gender { get; set; }

    public DeviceType DeviceType { get; set; }

}
