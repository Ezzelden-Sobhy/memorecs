using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models.BaseEntity
{
    public abstract class BaseEntityLight
    {
        [Display(Name = "Id")]
        public int Id { get; set; }

        [ScaffoldColumn(false)]
        [Required(ErrorMessage = "*")]
        [DefaultValue(false)]
        public bool Deleted { get; set; }

        [Display(Name = "Created On Utc")]
        public DateTime CreatedOnUtc { get; set; }

        [Display(Name = "Updated On Utc")]
        public DateTime UpdatedOnUtc { get; set; }


    }
}
