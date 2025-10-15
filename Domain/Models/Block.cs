using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using Domain.Models.Constants;
using Newtonsoft.Json;

namespace Domain.Models
{
    public class Block : EntityBase<int>, ILocalizedName, ILocalizedDescription, ILocalizedContent, ILocalizedImage 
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

        [Display(Name = "Address")]
        [UIHint("Tag")]
        public string? Address { get; set; }


        [Display(Name = "Mobile")]
        [UIHint("Tag")]
        public string? Mobile { get; set; }

        [Display(Name = "Email")]
        [UIHint("Tag")]
        public string? Email { get; set; }

        [Display(Name = "Fax")]
        [UIHint("Tag")]
        public string? Fax { get; set; }

        [Display(Name = "Location")]
        [UIHint("Textarea")]
        public string? Location { get; set; }

        public BlockType BlockType { get; set; }

        [Display(Name = "Arabic Description")]
        [UIHint("Editor")]
        public string? ArDescription { get; set; }
        [Display(Name = "English Description")]
        [UIHint("Editor")]
        public string? EnDescription { get; set; }

    }
    
}
