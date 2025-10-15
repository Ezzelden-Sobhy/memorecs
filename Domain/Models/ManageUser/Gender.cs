using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public enum Gender
{
    [Display(Name = "Male")]
    Male = 1,
    [Display(Name = "Female")]
    Female
}