using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Application.ViewModels.Country;

public class CountryLightVM
{
    public int Id {
        get;
        set;
    }

    public string Name { get; set; }
}