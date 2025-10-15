using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Template;
using Data.UnitOfWork;
using Domain.Models.Template;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class TemplateService : ServiceBase<Template>, ITemplateService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public TemplateService( IMapper mapper,  UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }

        public async Task<bool> AddAsync(TemplateVM TemplateVM)
        {
            try
            { 
                var Template = _mapper.Map<Template>(TemplateVM);
                await _UoW.TemplateRepository.AddAsync(Template);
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
        

        public async Task<bool> UpdateAsync(TemplateVM TemplateVM)
        {

            try
            {
                var Template = _mapper.Map<Template>(TemplateVM);
                _UoW.TemplateRepository.Update(Template);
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
                var city = await _UoW.TemplateRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    _UoW.TemplateRepository.Update(city);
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
            return await _UoW.TemplateRepository.Any(e =>e.Id == id  && e.Hidden != true);
        }
      
     
        public async Task<IEnumerable<TemplateVM>?> GetTemplateVmAsync(bool hidden = false)
        {
            return await _UoW.TemplateRepository.GetProjectionAsync<TemplateVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<TemplateVM?> GetTemplateAsync(int id, bool hidden = false)
        {
            return   await _UoW.TemplateRepository.GetFirstProjectionAsync<TemplateVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && ( hidden == false || e.Hidden != hidden));
        }
       
        public async Task<SelectList> GetSelectListAsync(int? selectedId = null)
        {
            var getTemplates = await GetTemplateVmAsync(true);
            return new SelectList(getTemplates, "Id", "EnName", selectedId);
        }

        public async Task<int> GetCountAsync(bool hidden = false)
        {
            return await _UoW.TemplateRepository.GetQuery().CountAsync( e => hidden == false || e.Hidden != hidden);
        }


        public async Task<IEnumerable<TemplateVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.TemplateRepository.GetProjectionAsync<TemplateVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }

    }
}