using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.City;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models.City;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class CityService : ServiceBase<City>, ICityService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public CityService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        public async Task<bool> AddAsync(CityVM cityVM)
        {
            try
            {
                var city = _mapper.Map<City>(cityVM);

                await _UoW.CityRepository.AddAsync(city);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.CreationFailed));

            return false;

        }

        public async Task<bool> UpdateAsync(CityVM cityVM)
        {

            try
            {
                var city = _mapper.Map<City>(cityVM);
                _UoW.CityRepository.Update(city);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var city = await _UoW.CityRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.Deleted = true;
                    _UoW.CityRepository.Update(city);

                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return true;
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.CityRepository.Any(e => e.Id == id && e.Hidden != true);
        }


        public async Task<IEnumerable<CityLightVM>?> GetCityVmAsync(int countryId, bool hidden = false)
        {
            return await _UoW.CityRepository.GetProjectionAsync<CityLightVM>(config: _mapper.ConfigurationProvider, language: "en",
            predicate: e => e.CountryId == countryId && (hidden == false || e.Hidden != hidden));
        }

        public async Task<CityVM?> GetCityAsync(int id, bool hidden = false)
        {
            return await _UoW.CityRepository.GetFirstProjectionAsync<CityVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }
        public async Task<SelectList> GetCitySelectListAsync(int countryId, int? selectedId = null)
        {
            var getCities = await GetCityVmAsync(countryId);
            return new SelectList(getCities, "Id", "Name", selectedId);
        }
        public async Task<JsonResult> GetCitySelectListAsync(int countryId)
        {
            var citiesSelectList = await GetCitySelectListAsync(countryId);
            return new JsonResult(citiesSelectList);
        }
        [HttpGet]


        public async Task<IEnumerable<CityVM>> GetAllAsync(int countryId, bool hidden = false)
        {
            return await _UoW.CityRepository.GetProjectionAsync<CityVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => e.CountryId == countryId && (hidden == false || e.Hidden != hidden));
        }

        public async Task<SelectList> GetCountryselectListAsync(int? selectedId = null)
        {
            try
            {
                var countries = await _UoW.CityRepository.GetProjectionAsync<SelectListItem>(
                    config: _mapper.ConfigurationProvider,
                    language: "en");

                if (countries != null && countries.Any())
                {
                    return new SelectList(countries, "Value", "Text", selectedId);
                }
                else
                {

                    return new SelectList(Enumerable.Empty<SelectListItem>(), "Value", "Text");
                }
            }
            catch (Exception ex)
            {
                // Handle exception
                throw;
            }
        }

        public async Task<IEnumerable<SelectListItem>> GetCitiesByCountriesSelectListItemsAsync(List<int> countriesIds)
        {
            return await _UoW.CityRepository
                 .GetQuery()
                 .AsNoTracking()
                 .Where(c => countriesIds.Contains(c.CountryId) && !c.Hidden && !c.Deleted)
                 .Include(c => c.Country)
                 .Select(c => new SelectListItem
                 {
                     Text = c.EnName,
                     Value = c.Id.ToString(),
                     Group = new SelectListGroup { Name = c.Country.EnName }
                 }).ToListAsync();
        }
    }
}
