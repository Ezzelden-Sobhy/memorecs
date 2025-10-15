using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Material.MaterialItem;
using Data.UnitOfWork;
using Domain.Models.Material.MaterialItem;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class MaterialItemService : ServiceBase<MaterialItem>, IMaterialItemService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public MaterialItemService( IMapper mapper,  UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        public async Task<SelectList> GetMaterialItemSelectListAsync(int materialCategoryId, int? selectedId = null)
        {
            var getCategories = await _UoW.MaterialItemRepository
                .GetProjectionAsync<MaterialItemVM>(config: _mapper.ConfigurationProvider,language: "en",
                    predicate: e => e.MaterialCategoryId == materialCategoryId && !e.Hidden);
            
            return new SelectList(getCategories, "Id", "EnName", selectedId);
        }

        public async Task<bool> AddAsync(MaterialItemVM MaterialItemVM)
        {
            try
            { 
                var MaterialItem = _mapper.Map<MaterialItem>(MaterialItemVM);
                await _UoW.MaterialItemRepository.AddAsync(MaterialItem);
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
        

        public async Task<bool> UpdateAsync(MaterialItemVM MaterialItemVM)
        {

            try
            {
                var MaterialItem = _mapper.Map<MaterialItem>(MaterialItemVM);
                _UoW.MaterialItemRepository.Update(MaterialItem);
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
                var city = await _UoW.MaterialItemRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    _UoW.MaterialItemRepository.Update(city);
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
            return await _UoW.MaterialItemRepository.Any(e =>e.Id == id  && e.Hidden != true);
        }
      
     
        public async Task<IEnumerable<MaterialItemVM>?> GetMaterialItemVmAsync(bool hidden = false)
        {
            return await _UoW.MaterialItemRepository.GetProjectionAsync<MaterialItemVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<MaterialItemVM?> GetMaterialItemAsync(int id, bool hidden = false)
        {
            return   await _UoW.MaterialItemRepository.GetFirstProjectionAsync<MaterialItemVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && ( hidden == false || e.Hidden != hidden));
        }
       
        public async Task<int> GetCountAsync(bool hidden = false)
        {
            return await _UoW.MaterialItemRepository.GetQuery().CountAsync( e => hidden == false || e.Hidden != hidden);
        }


        public async Task<IEnumerable<MaterialItemVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.MaterialItemRepository.GetProjectionAsync<MaterialItemVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }

    }
}