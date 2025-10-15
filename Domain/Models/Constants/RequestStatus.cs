using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum RequestStatus
{
    [Display(Name = "Pending")]
    Pending,
    [Display(Name = "Approved")]
    Approved,
    [Display(Name = "Canceled")]
    Canceled
}