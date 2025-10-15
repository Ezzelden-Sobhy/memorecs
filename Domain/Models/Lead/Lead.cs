using Domain.Models.Base;
using Domain.Models.Base.Extentions;
using Domain.Models.Constants;

namespace Domain.Models.Lead;

public class Lead : EntityBase<int> , ICountryEntity, ICityEntity
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    public int CountryId { get; set; }
    
    public int CityId { get; set; }

    public string? FullName { get; set; }
    
    public string? Email { get; set; }
    public string? Picture { get; set; }
    
    public string? Mobile { get; set; }
    
    public string? CompanyName { get; set; }
    
    public LeadSource Source { get; set; }
    
    public LeadStatus Status { get; set; }
    
        
    public string? Address { get; set; }
    
    public string? Location { get; set; }
    
    public City.City? City { get; set; }
    
    public Country.Country? Country { get; set; }
    
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
    public Partner.Partner? Partner { get; set; }

}