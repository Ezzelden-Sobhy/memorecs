using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public enum Provider
{
    [Display(Name = "Google")]
    Google = 1,
    [Display(Name = "Apple")]
    Apple,
    [Display(Name = "Facebook")]
    Facebook,
    [Display(Name = "Web")]
    Web,
}