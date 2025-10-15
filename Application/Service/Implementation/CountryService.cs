using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Country;
using Data.UnitOfWork;
using Domain.Models.City;
using Domain.Models.Country;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Implementation
{
    public class CountryService : ServiceBase<Country>, ICountryService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public CountryService( IMapper mapper,  UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


    

        public async Task<bool> AddAsync(CountryVM CountryVM)
        {
            try
            { 
                var country = _mapper.Map<Country>(CountryVM);

                await _UoW.CountryRepository.AddAsync(country);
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

        public async Task<bool> UpdateAsync(CountryVM CountryVM)
        {

            try
            {
                var country = _mapper.Map<Country>(CountryVM);
                 _UoW.CountryRepository.Update(country);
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
                var city = await _UoW.CountryRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.Deleted = true;
                    _UoW.CountryRepository.Update(city);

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
            return await _UoW.CountryRepository.Any(e =>e.Id == id  && e.Hidden != true);
        }


        public async Task<CountryVM?> GetCountryAsync(int id, bool hidden = false)
        {
            return   await _UoW.CountryRepository.GetFirstProjectionAsync<CountryVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && ( hidden == false || e.Hidden != hidden));
        }
        public async Task<SelectList> GetCountrySelectListAsync( int? selectedId = null)
        {
            var getCities = await _UoW.CountryRepository.GetProjectionAsync<CountryLightVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => !e.Hidden);
            return new SelectList(getCities, "Id", "Name", selectedId);
        }


        public async Task<IEnumerable<CountryVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.CountryRepository.GetProjectionAsync<CountryVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<SelectList> GetCountryselectListAsync(int? selectedId = null)
        {
           
                try
                {
                    var countries = await _UoW.CountryRepository.GetProjectionAsync<SelectListItem>(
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
    }
}
