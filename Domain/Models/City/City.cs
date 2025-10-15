using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Domain.Models.City;

public class City : EntityBase<int>, ILocalizedName {

    public int CountryId { get; set; }
    
    public string? ArName { get; set; }

    public string? EnName { get; set; }
    public Country.Country? Country { get; set; }
}
