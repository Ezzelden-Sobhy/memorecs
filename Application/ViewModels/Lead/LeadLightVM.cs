using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Constants;

namespace Application.ViewModels.Lead;

public class LeadLightVM : EntityBase<int>
{
    public int Id { get; set; }
    
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }
    
    [Display(Name = "Country")]
    public string CountryName { get; set; }
    [Display(Name = "City")]
    public string CityName { get; set; }

    public string? FullName { get; set; }
    
    public string? Email { get; set; }
    public string? Address { get; set; }

    [UIHint("PicUploader")]
    public string? Picture { get; set; }

    public string? Mobile { get; set; }
    
    [Display(Name = "Company")]
    public string? CompanyName { get; set; }
    
    public LeadSource Source { get; set; }
    public LeadStatus Status { get; set; }
    public bool IsPartner { get; set; }
}