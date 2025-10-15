using Domain.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.AboutUs
{
    public class AboutUsVM
    {

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }

        [Display(Name = "Arabic Content")]
        [UIHint("Editor")]
        public string? ArContent { get; set; }
        [Display(Name = "English Content")]
        [UIHint("Editor")]
        public string? EnContent { get; set; }

        [Display(Name = "Arabic Description")]
        [UIHint("Textarea")]
        public string? ArDescription { get; set; }
        [Display(Name = "English Description")]
        [UIHint("Textarea")]
        public string? EnDescription { get; set; }

        [Display(Name = "Picture")]
        [UIHint("PicUploader")]
        public string? Picture { get; set; }


        public int Id { get; set; }
        public DateTime CreatedOnUtc { get; set; } = Extantion.AddUtcTime();
        public DateTime UpdatedOnUtc { get; set; } = Extantion.AddUtcTime();

        [Display(Name = "Display Order")]
        [DefaultValue(10)]
        public int? DisplayOrder { get; set; }

        [Display(Name = "Hidden")]
        [Required(ErrorMessage = "*")]
        [DefaultValue(false)]
        public bool Hidden { get; set; }

        [ScaffoldColumn(false)]
        [Required(ErrorMessage = "*")]
        [DefaultValue(false)]
        public bool Deleted { get; set; }
    }
}
