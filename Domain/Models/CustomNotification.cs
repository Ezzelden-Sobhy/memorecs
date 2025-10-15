using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Domain.Models;

public class CustomNotification : EntityBase<int> {

    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Title")]
    public string Title { get; set; }

    [Display(Name = "Content")]
    [UIHint("Textarea")]
    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 255 character")]
    public string Content { get; set; }

    [Display(Name = "Sent Count")]
    [DefaultValue(0)]
    public int SentCount { get; set; }

    [Display(Name = "User Type")]
    public UserType UserType { get; set; }

    [Display(Name = "Device Type")]
    public DeviceType DeviceType { get; set; }

}
