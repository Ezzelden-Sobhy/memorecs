using Application.Service.Interface.Base;
using Application.ViewModels.City;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Interface
{
    public interface ICityService : IService
    {
        public Task<IEnumerable<CityVM>> GetAllAsync(int countryId, bool hidden = false);

        Task<IEnumerable<CityLightVM>?> GetCityVmAsync(int countryId, bool hidden = false);

        public Task<CityVM?> GetCityAsync(int id, bool hidden = false);

        public Task<SelectList> GetCitySelectListAsync(int countryId, int? selectedId = null);
        public Task<IEnumerable<SelectListItem>> GetCitiesByCountriesSelectListItemsAsync(List<int> countriesIds);
        public Task<SelectList> GetCountryselectListAsync(int? selectedId = null);

        public Task<bool> AddAsync(CityVM city);

        public Task<bool> UpdateAsync(CityVM city);

        public Task<bool> DeleteAsync(int id);

        public Task<bool> AnyAsync(int id);
    }
}
