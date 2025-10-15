using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Application.ViewModels.Partner;

public class PartnerLightVM : EntityBase<int> 
{
    public string? LeadId { get; set; }
    
    [Display(Name = "Lead Name")]
    public string? LeadName { get; set; }
    
    [Display(Name = "Mobile")]
    public string? Mobile { get; set; }
    
    [Display(Name = "Email")]
    public string? Email { get; set; }
    
    [Display(Name = "Address")]
    public string? Address { get; set; }
    
    [Display(Name = "Location")]
    public string? Location { get; set; }

    [Display(Name = "Picture")]
    [UIHint("PicUploader")]
    public string? Picture { get; set; }

    [Display(Name = "Company Name")]
    public string? CompanyName { get; set; }
}