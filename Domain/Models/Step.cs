using Domain.Models.Base.Extentions.Localization;
using Domain.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class Step : EntityBase<int>, ILocalizedName, ILocalizedContent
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

        [Display(Name = " Picture")]
        [UIHint("FileUploader")]
        public string? Picture { get; set; }
        [Display(Name = " Step Number")]
        public int? StepNumber { get; set; }




    }
}
