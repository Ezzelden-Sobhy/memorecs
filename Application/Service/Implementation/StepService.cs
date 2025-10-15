using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Step;
using AutoMapper;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class StepService : ServiceBase<Step>, IStepService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly IMemoryCache _cache;

        public StepService(IMapper mapper, UnitOfWork uoW, IMemoryCache cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = cache;
        }


        public async Task<bool> AddAsync(StepVM stepVM)
        {
            try
            {
                var step = _mapper.Map<Step>(stepVM);

                await _UoW.StepRepository.AddAsync(step);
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

        public async Task<bool> UpdateAsync(StepVM stepVM)
        {

            try
            {
                var step = _mapper.Map<Step>(stepVM);
                _UoW.StepRepository.UpdateV2(step);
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
                var city = await _UoW.StepRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.Deleted = true;
                    _UoW.StepRepository.Update(city);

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
            return await _UoW.StepRepository.Any(e => e.Id == id && !e.Hidden && !e.Deleted);
        }


        public async Task<IEnumerable<StepLightVM>?> GetLightAsync(string language)
        {
            var cacheKey = $"GetLightAsync_{language}";
            if (_cache.TryGetValue(cacheKey, out IEnumerable<StepLightVM>? steps))
            {
                return steps;
            }

            steps = await _UoW.StepRepository.GetProjectionAsync<StepLightVM>(config: _mapper.ConfigurationProvider, language: language,
                predicate: e => !e.Hidden);

            _cache.Set(cacheKey, steps, Config.GetCacheEntryOptionDays(Config.CacheDays));
            return steps;
        }

        public async Task<StepVM?> GetAsync(int id)
        {
            return await _UoW.StepRepository.GetFirstProjectionAsync<StepVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && !e.Hidden && !e.Deleted);
        }



        public async Task<IEnumerable<StepVM>> GetAllAsync()
        {
            return await _UoW.StepRepository.GetProjectionAsync<StepVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => !e.Deleted);
        }


    }
}
