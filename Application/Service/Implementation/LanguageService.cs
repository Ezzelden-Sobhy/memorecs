using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Language;
using Data.UnitOfWork;
using Domain.Models.Language;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class LanguageService : ServiceBase<Language>, ILanguageService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public LanguageService( IMapper mapper,  UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        public async Task<SelectList> GetSelectList(int? selectedId = null)
        {
            var getLanguages = await _UoW.LanguageRepository
                .GetProjectionAsync<LanguageLightVM>(config: _mapper.ConfigurationProvider,language: "en",
                    predicate: e => !e.Hidden);
            return new SelectList(getLanguages, "Id", "Name", selectedId);
        }
        public async Task<bool> AddAsync(LanguageVM LanguageVM)
        {
            try
            { 
                var Language = _mapper.Map<Language>(LanguageVM);
                await _UoW.LanguageRepository.AddAsync(Language);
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
        

        public async Task<bool> UpdateAsync(LanguageVM LanguageVM)
        {

            try
            {
                var Language = _mapper.Map<Language>(LanguageVM);
                _UoW.LanguageRepository.Update(Language);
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
        
        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var city = await _UoW.LanguageRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    _UoW.LanguageRepository.Update(city);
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
            return await _UoW.LanguageRepository.Any(e =>e.Id == id  && e.Hidden != true);
        }
      
     
        public async Task<IEnumerable<LanguageVM>?> GetLanguageVmAsync(bool hidden = false)
        {
            return await _UoW.LanguageRepository.GetProjectionAsync<LanguageVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<LanguageVM?> GetLanguageAsync(int id, bool hidden = false)
        {
            return   await _UoW.LanguageRepository.GetFirstProjectionAsync<LanguageVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && ( hidden == false || e.Hidden != hidden));
        }
       
        public async Task<int> GetCountAsync(bool hidden = false)
        {
            return await _UoW.LanguageRepository.GetQuery().CountAsync( e => hidden == false || e.Hidden != hidden);
        }


        public async Task<IEnumerable<LanguageVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.LanguageRepository.GetProjectionAsync<LanguageVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }

    }
}