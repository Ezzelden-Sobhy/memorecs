using Domain.Models.Base;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class PartnerRegistration : EntityBase<int>
    {

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
        public string? Email { get; set; }

        [Display(Name = "Mobile")]
        [RegularExpression(@"^\+?\d{1,4}[\s\-]?\d{1,14}$", ErrorMessage = "MobileNumberRequired")]
        public string? Mobile { get; set; }

        [Display(Name = "Subject")]
        public string? Subject { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Message")]
        public string Message { get; set; }

        [Display(Name = "Address")]
        [UIHint("Tag")]
        public string? Address { get; set; }



    }

    public class PartnerRegistrationVM
    {

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
        public string? Email { get; set; }

        [Display(Name = "Mobile")]
        [RegularExpression(@"^\+?\d{1,4}[\s\-]?\d{1,14}$", ErrorMessage = "MobileNumberRequired")]
        public string? Mobile { get; set; }

        [Display(Name = "Subject")]
        public string? Subject { get; set; }

        [Required(ErrorMessage = "This {0} field is required")]
        [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
        [Display(Name = "Message")]
        public string Message { get; set; }

        [Display(Name = "Address")]
        [UIHint("Tag")]
        public string? Address { get; set; }
        [JsonProperty("g-recaptcha-response")]
        public string? g_recaptcha_response { get; set; }

    }


    public class PartnerRegistrationDataTable
    {

        [SearchableInt]
        [Sortable(Default = false)]
        public int Id { get; set; }


        [SearchableString]
        [Sortable]
        public string? Name { get; set; }

        [SearchableString]
        [Sortable]
        public string? Email { get; set; }

        [SearchableString]
        [Sortable]
        public string? Mobile { get; set; }

        [SearchableString]
        [Sortable]
        public string? Address { get; set; }


        [SearchableString]
        [Sortable]
        public string? Subject { get; set; }

        [SearchableString]
        [Sortable]
        public string? Message { get; set; }

        [SearchableDateTime]
        [Sortable]
        public string? CreatedOnUtc { get; set; }
    }
}
