using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants
{
    public enum RecordSource
    {
        [Display(Name = "Normal")] Normal,
        [Display(Name = "Distributor")] Distributor,
    }
}