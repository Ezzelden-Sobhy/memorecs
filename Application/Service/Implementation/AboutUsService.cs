using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.AboutUs;
using AutoMapper;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.Country;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class AboutUsService : ServiceBase<Country>, IAboutUsService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly IMemoryCache _cache;

        public AboutUsService(IMapper mapper, UnitOfWork uoW, IMemoryCache memoryCache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = memoryCache;
        }


        public async Task<bool> AddAsync(AboutUsVM CountryVM)
        {
            try
            {
                var country = _mapper.Map<AboutUs>(CountryVM);

                await _UoW.AboutUsRepository.AddAsync(country);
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

        public async Task<bool> UpdateAsync(AboutUsVM CountryVM)
        {
            try
            {
                var country = _mapper.Map<AboutUs>(CountryVM);
                _UoW.AboutUsRepository.Update(country);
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
                var city = await _UoW.AboutUsRepository.GetByIdAsync(id);
                if (city != null)
                {
                    city.Deleted = true;
                    _UoW.AboutUsRepository.Update(city);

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
            return await _UoW.AboutUsRepository.Any(e => e.Id == id && e.Hidden != true);
        }


        public async Task<IEnumerable<AboutUsWebVM>?> GetAboutUsWebVMAsync(string language)
        {
            var cacheKey = $"GetAboutUsWebVMAsync_{language}";
            if (_cache.TryGetValue(cacheKey, out IEnumerable<AboutUsWebVM>? aboutUsList))
            {
                return aboutUsList;
            }

            aboutUsList = await _UoW.AboutUsRepository.GetProjectionAsync<AboutUsWebVM>(
                config: _mapper.ConfigurationProvider, language: language,
                predicate: e => !e.Hidden);

            _cache.Set(cacheKey, aboutUsList, Config.GetCacheEntryOptionDays(Config.CacheDays));
            return aboutUsList;
        }

        public async Task<AboutUsVM?> GetCountryAsync(int id)
        {
            return await _UoW.AboutUsRepository.GetFirstProjectionAsync<AboutUsVM>(
                config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && !e.Deleted);
        }


        public async Task<IEnumerable<AboutUsVM>> GetAllAsync()
        {
            return await _UoW.AboutUsRepository.GetProjectionAsync<AboutUsVM>(config: _mapper.ConfigurationProvider,
                language: "en",
                predicate: e => !e.Deleted);
        }
    }
}