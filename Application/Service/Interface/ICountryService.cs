using Application.Service.Interface.Base;
using Application.ViewModels.Country;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Interface
{
    public interface ICountryService : IService
    {
        public Task<IEnumerable<CountryVM>> GetAllAsync(bool hidden = false);
        
        public Task<CountryVM?> GetCountryAsync(int id, bool hidden = false);
        
        public Task<SelectList> GetCountrySelectListAsync(int? selectedId = null);

        public Task<bool> AddAsync(CountryVM Country);
        
        public Task<bool> UpdateAsync(CountryVM Country);
        
        public Task<bool> DeleteAsync(int id);
        
        public Task<bool> AnyAsync(int id);
        public Task<SelectList> GetCountryselectListAsync(int? selectedId = null);

    }
}
