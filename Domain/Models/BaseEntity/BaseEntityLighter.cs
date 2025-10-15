using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.BaseEntity
{
    public class BaseEntityLighter
    {


        [Display(Name = "Created On Utc")]
        public DateTime CreatedOnUtc { get; set; }

        [Display(Name = "Updated On Utc")]
        public DateTime UpdatedOnUtc { get; set; }
    }
}
