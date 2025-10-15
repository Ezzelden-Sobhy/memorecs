using Application.Service.Interface.Base;
using Application.ViewModels.Material;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface IMaterialCategoryService : IService
    {
        public Task<IEnumerable<MaterialCategoryVM>> GetAllAsync(bool hidden = false);
        
        Task<IEnumerable<MaterialCategoryVM>?> GetMaterialCategoryVmAsync(string language , bool hidden = false);
        
        public Task<MaterialCategoryVM?> GetMaterialCategoryAsync(int id, bool hidden = false);
        public Task<SelectList> GetParentCategoriesSelectList(int? id= null,int? selectedId = null);

        public Task<SelectList> GetSubCategorySelectListAsync(int? selectedId = null);
        public Task<SelectList> GetProductCategorySelectListAsync(int? selectedId = null);

        public Task<int> GetCountAsync(bool hidden = false);

        public Task<bool> AddAsync(MaterialCategoryVM MaterialCategory);
        
        public Task<bool> UpdateAsync(MaterialCategoryVM MaterialCategory);
        
        public Task<bool> DeleteAsync(int id,string currentUserId);
        
        public Task<bool> AnyAsync(int id);
    }
}
