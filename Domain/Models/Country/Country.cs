using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;

namespace Domain.Models.Country;

public class Country : EntityBase<int>, ILocalizedName
{
    public string? EnName { get; set; }
    public string? ArName { get; set; }

    public ICollection<City.City>? Cities { get; set; }
}