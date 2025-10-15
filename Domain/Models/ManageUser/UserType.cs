using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public enum UserType
{
    [Display(Name = "Dashboard")]
    Dashboard,
    [Display(Name = "User")]
    User,
    [Display(Name = "Guest")]
    Guest,
    [Display(Name = "Admin")]
    Admin,
    [Display(Name = "Distributor")]
    Distributor,
}