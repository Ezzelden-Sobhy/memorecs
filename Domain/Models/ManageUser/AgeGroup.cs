using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public enum AgeGroup
{
    [Display(Name = "From 18 to 25")]
    From18To25,
    [Display(Name = "From 26 to 40")]
    From26To40,
    [Display(Name = "From 41 to 55")]
    From41To55,
    [Display(Name = "Above 55")]
    Above55,
}