using Domain.Models.Base.Extentions.Localization;
using Domain.Models.Base;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Domain.Models.Banner
{
    public class Banner : EntityBase<int>, ILocalizedName, ILocalizedDescription, ILocalizedContent, ILocalizedImage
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


        [Display(Name = "English Picture")]
        [UIHint("PicUploader")]
        public string? EnPicture { get; set; }


        [Display(Name = "Arabic Picture")]
        [UIHint("PicUploader")]
        public string? ArPicture { get; set; }

        [Display(Name = "Arabic Description")]
        [UIHint("Editor")]
        public string? ArDescription { get; set; }
        [Display(Name = "English Description")]
        [UIHint("Editor")]
        public string? EnDescription { get; set; }


        [DisplayName("Website URL")]
        public string? WebsiteURL { get; set; }
    }
}
