using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Domain.Models;

public class UserNotification : EntityBase<int> {
    [Display(Name = "Title")]
    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string ArTitle { get; set; }

    [Display(Name = "Title")]
    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string EnTitle { get; set; }

    [Display(Name = "Arabic Message")]
    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 255 character")]
    public string ArMessage { get; set; }

    [Display(Name = "English Message")]
    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 255 character")]
    public string EnMessage { get; set; }

    public string UserId { get; set; }

    [DefaultValue(false)]
    public bool Seen { get; set; }

    public ApplicationUser? User { get; set; }

}

public class NotificationVM {
    public int Id { get; set; }
    public string Title { get; set; }

    public string Message { get; set; }

    public bool Seen { get; set; }

}