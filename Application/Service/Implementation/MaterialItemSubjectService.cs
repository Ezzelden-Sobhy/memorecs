using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Material.MaterialItemSubject;
using Data.UnitOfWork;
using Domain.Models.Material.MaterialItemSubject;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class MaterialItemSubjectService : ServiceBase<MaterialItemSubject>, IMaterialItemSubjectService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public MaterialItemSubjectService( IMapper mapper,  UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }
     

        public async Task<bool> AddAsync(MaterialItemSubjectVM MaterialItemSubjectVM)
        {
            try
            { 
                var MaterialItemSubject = _mapper.Map<MaterialItemSubject>(MaterialItemSubjectVM);
                await _UoW.MaterialItemSubjectRepository.AddAsync(MaterialItemSubject);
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
        

        public async Task<bool> UpdateAsync(MaterialItemSubjectVM MaterialItemSubjectVM)
        {

            try
            {
                var MaterialItemSubject = _mapper.Map<MaterialItemSubject>(MaterialItemSubjectVM);
                _UoW.MaterialItemSubjectRepository.Update(MaterialItemSubject);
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
                var city = await _UoW.MaterialItemSubjectRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    _UoW.MaterialItemSubjectRepository.Update(city);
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
            return await _UoW.MaterialItemSubjectRepository.Any(e =>e.Id == id  && e.Hidden != true);
        }
      
     
        public async Task<IEnumerable<MaterialItemSubjectVM>?> GetMaterialItemSubjectVmAsync(bool hidden = false)
        {
            return await _UoW.MaterialItemSubjectRepository.GetProjectionAsync<MaterialItemSubjectVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<MaterialItemSubjectVM?> GetMaterialItemSubjectAsync(int id,int materialItemId, bool hidden = false)
        {
            return   await _UoW.MaterialItemSubjectRepository.GetFirstProjectionAsync<MaterialItemSubjectVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && e.MaterialItemId == materialItemId && ( hidden == false || e.Hidden != hidden));
        }
       
        public async Task<int> GetCountAsync(bool hidden = false)
        {
            return await _UoW.MaterialItemSubjectRepository.GetQuery().CountAsync( e => hidden == false || e.Hidden != hidden);
        }


        public async Task<IEnumerable<MaterialItemSubjectVM>> GetAllAsync(int materialItemId,bool hidden = false)
        {
            return await _UoW.MaterialItemSubjectRepository.GetProjectionAsync<MaterialItemSubjectVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e =>e.MaterialItemId == materialItemId && (hidden == false || e.Hidden != hidden));
        }

    }
}