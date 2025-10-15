using Application.Attribute;
using Domain.Models.Base;
using Domain.Models.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.Lead;

public class LeadVM : EntityBase<int>
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Country")]
    public int CountryId { get; set; }


    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "City")]
    public int CityId { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; }

    [Display(Name = "Picture")]
    [UIHint("PicUploader")]
    public string? Picture { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "This {0} field is not a valid email address")]
    [EmailDomain(ErrorMessage = "Email must contain a valid domain.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Mobile")]
    [RegularExpression(@"^(\+?\d{11,17})$", ErrorMessage = "Invalid Mobile Number")]
    public string Mobile { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Company Name")]
    public string CompanyName { get; set; }



    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Address")]
    [UIHint("Textarea")]
    public string Address { get; set; }

    [Display(Name = "Location")]
    [Url(ErrorMessage = "Please enter a valid URL")]
    public string? Location { get; set; }


    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Source")]
    public LeadSource Source { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Status")]
    public LeadStatus Status { get; set; }



}