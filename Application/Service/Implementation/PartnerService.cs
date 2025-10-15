using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Partner;
using AutoMapper;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models.Partner;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class PartnerService : ServiceBase<Partner>, IPartnerService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly IMemoryCache _cache;


        public PartnerService(IMapper mapper, UnitOfWork uoW, IMemoryCache cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = cache;
        }


        public async Task<bool> AddAsync(PartnerVM PartnerVM)
        {
            try
            {
                var Partner = _mapper.Map<Partner>(PartnerVM);
                await _UoW.PartnerRepository.AddAsync(Partner);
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


        public async Task<bool> UpdateAsync(PartnerVM PartnerVM)
        {
            try
            {
                var Partner = _mapper.Map<Partner>(PartnerVM);
                _UoW.PartnerRepository.Update(Partner);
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
                var city = await _UoW.PartnerRepository.GetByIdAsync(id);
                if (city != null)
                {
                    city.Deleted = true;
                    _UoW.PartnerRepository.Update(city);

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
            return await _UoW.PartnerRepository.Any(e => e.Id == id && e.Hidden != true);
        }


        public async Task<IEnumerable<PartnerLightVM>?> GetPartnerVmAsync(string language, bool hidden = false)
        {
            return await _UoW.PartnerRepository.GetProjectionAsync<PartnerLightVM>(
                config: _mapper.ConfigurationProvider, language: language,
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<PartnerVM?> GetPartnerAsync(int id, bool hidden = false)
        {
            return await _UoW.PartnerRepository.GetFirstProjectionAsync<PartnerVM>(
                config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }

        public async Task<SelectList> GetSelectListAsync(string language, int? selectedId = null)
        {
            var partners = await GetPartnerVmAsync(language, hidden: true);
            return new SelectList(partners, "Id", "LeadName", selectedId);
        }

        public async Task<int> GetCountAsync()
        {
            return await _UoW.PartnerRepository.GetQuery().AsNoTracking().Where(c => !c.Deleted && !c.Lead.Deleted)
                .Select(c => c.Id).CountAsync();
        }

        public async Task<IEnumerable<PartnerLightVM>> GetAllAsync(bool hidden = false)
        {
            var cacheKey = $"GetAllAsync_{hidden}";
            if (_cache.TryGetValue(cacheKey, out IEnumerable<PartnerLightVM>? partners))
            {
                return partners;
            }

            partners = await _UoW.PartnerRepository.GetProjectionAsync<PartnerLightVM>(
                config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => hidden == false || (e.Lead != null && e.Lead.Hidden != hidden));

            _cache.Set(cacheKey, partners, Config.GetCacheEntryOptionDays(Config.CacheDays));
            return partners;
        }
    }
}