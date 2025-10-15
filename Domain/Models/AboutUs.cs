using Domain.Models.Base.Extentions.Localization;
using Domain.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class AboutUs : EntityBase<int>, ILocalizedName,ILocalizedDescription , ILocalizedContent
    {
        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Arabic Name")]
        public string ArName { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "English Name")]
        public string EnName { get; set; }
      
        public string? ArContent { get; set; }
   
        public string? EnContent { get; set; }
        public string? ArDescription { get; set; }
        public string? EnDescription { get; set; }

        public string? Picture { get; set; }
    }
}
