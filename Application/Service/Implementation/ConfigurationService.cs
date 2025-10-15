using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using AutoMapper;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class ConfigurationService : ServiceBase<Configuration>, IConfigurationService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly IMemoryCache _cache;

        public ConfigurationService(IMapper mapper, UnitOfWork uoW, IMemoryCache cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = cache;
        }

        public async Task<bool> AddAsync(Configuration configuration)
        {

            try
            {
                await _UoW.ConfigurationRepository.AddAsync(configuration);
                var result = await _UoW.SaveChangesAsync(false) > 0;
                if (result)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;

                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.CreationFailed));

            return false;

        }

        public async Task<bool> UpdateAsync(Configuration configuration)
        {
            try
            {
                _UoW.ConfigurationRepository.UpdateV2(configuration);
                var result = await _UoW.SaveChangesAsync(false) > 0;
                if (result)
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
                var Configuration = await _UoW.ConfigurationRepository.GetByIdAsync(id);
                if (Configuration != null)
                {

                    Configuration.Deleted = true;
                    await _UoW.SaveChangesAsync(isTransaction: false);
                    PushLog(Message(CommandResultType.DeleteSuccess));

                    return true;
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
            return await _UoW.ConfigurationRepository.Any(e => e.Id == id);
        }


        public async Task<IEnumerable<ConfigurationVM>> GetConfigurationVmAsync(bool hidden = false)
        {
            return await _UoW.ConfigurationRepository.GetProjectionAsync<ConfigurationVM>(config: _mapper.ConfigurationProvider,
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<Configuration?> GetConfigurationAsync(int id, bool hidden = false)
        {
            return await _UoW.ConfigurationRepository.GetFirstAsync(e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }

        public async Task<Configuration?> GetFirstConfigurationAsync(bool hidden = false)
        {
            //cache this method.
            var cacheKey = $"GetFirstConfigurationAsync_{hidden}";
            if (_cache.TryGetValue(cacheKey, out Configuration? configuration))
            {
                return configuration;
            }
            configuration = await _UoW.ConfigurationRepository.GetFirstAsync(e => (hidden == false || e.Hidden != hidden));
            _cache.Set(cacheKey, configuration, Config.GetCacheEntryOptionDays(Config.CacheDays));
            return configuration;
        }

        public async Task<IEnumerable<Configuration>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.ConfigurationRepository.GetAsync(predicate: e => hidden == false || e.Hidden != hidden,
                orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));
        }






    }
}