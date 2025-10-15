using AutoMapper;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Material;
using Data.UnitOfWork;
using Domain.Models.Material;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class MaterialCategoryService : ServiceBase<MaterialCategory>, IMaterialCategoryService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public MaterialCategoryService( IMapper mapper,  UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }
     

        public async Task<bool> AddAsync(MaterialCategoryVM MaterialCategoryVM)
        {
            try
            { 
                var MaterialCategory = _mapper.Map<MaterialCategory>(MaterialCategoryVM);
                await _UoW.MaterialCategoryRepository.AddAsync(MaterialCategory);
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
        

        public async Task<bool> UpdateAsync(MaterialCategoryVM MaterialCategoryVM)
        {

            try
            {
                var MaterialCategory = _mapper.Map<MaterialCategory>(MaterialCategoryVM);
                _UoW.MaterialCategoryRepository.Update(MaterialCategory);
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
                var city = await _UoW.MaterialCategoryRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    _UoW.MaterialCategoryRepository.Update(city);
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
            return await _UoW.MaterialCategoryRepository.Any(e =>e.Id == id  && e.Hidden != true);
        }


      
     
        public async Task<IEnumerable<MaterialCategoryVM>?> GetMaterialCategoryVmAsync(string language , bool hidden = false)
        {
            return await _UoW.MaterialCategoryRepository.GetProjectionAsync<MaterialCategoryVM>(config: _mapper.ConfigurationProvider,language: language,
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<MaterialCategoryVM?> GetMaterialCategoryAsync(int id, bool hidden = false)
        {
            return   await _UoW.MaterialCategoryRepository.GetFirstProjectionAsync<MaterialCategoryVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && ( hidden == false || e.Hidden != hidden));
        }
       
        public async Task<int> GetCountAsync(bool hidden = false)
        {
            return await _UoW.MaterialCategoryRepository.GetQuery().CountAsync( e => hidden == false || e.Hidden != hidden);
        }


        public async Task<IEnumerable<MaterialCategoryVM>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.MaterialCategoryRepository.GetProjectionAsync<MaterialCategoryVM>(config: _mapper.ConfigurationProvider,language: "en",
                predicate: e => hidden == false || e.Hidden != hidden);
        }
        
        public async Task<SelectList> GetParentCategoriesSelectList(int? id = null,int? selectedId = null)
        {
            var parentCategoryList = await _UoW.MaterialItemRepository.GetQuery().Where(e=> !e.Hidden).Select(p => p.MaterialCategoryId).ToListAsync();
            
            var getCategories = await _UoW.MaterialCategoryRepository
                .GetProjectionAsync<MaterialCategoryLightVM>(config: _mapper.ConfigurationProvider,language: "en",
                    predicate: e =>!parentCategoryList.Contains(e.Id) && (id == null && e.Id != id) && !e.Hidden);
            return new SelectList(getCategories, "Id", "Name", selectedId);
        }
        
        public async Task<SelectList> GetProductCategorySelectListAsync(int? selectedId = null)
        {
            var itemCategoryIds = await _UoW.MaterialItemRepository.GetQuery().Where(e=> !e.Hidden)
                .Select(p => p.MaterialCategoryId).ToListAsync();
            
            var getCategories = await _UoW.MaterialCategoryRepository
                .GetProjectionAsync<MaterialCategoryLightVM>(config: _mapper.ConfigurationProvider,language: "en",
                    predicate: e => itemCategoryIds.Contains(e.Id) && !e.Hidden);
            
            return new SelectList(getCategories, "Id", "Name", selectedId);
        }
        public async Task<SelectList> GetSubCategorySelectListAsync(int? selectedId = null)
        {
            var parentCategoryList = await _UoW.MaterialCategoryRepository.GetQuery().Where(e=> !e.Hidden)
                .Select(p => p.ParentMaterialCategoryId).ToListAsync();
            
            var getCategories = await _UoW.MaterialCategoryRepository
                .GetProjectionAsync<MaterialCategoryLightVM>(config: _mapper.ConfigurationProvider,language: "en",
                    predicate: e =>!parentCategoryList.Contains(e.Id)  && !e.Hidden);
            return new SelectList(getCategories, "Id", "Name", selectedId);
            
        }

    }
}