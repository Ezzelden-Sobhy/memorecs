using Application.Service.Interface.Base;
using Application.ViewModels.Material.MaterialItem;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface IMaterialItemService : IService
    {
        public Task<IEnumerable<MaterialItemVM>> GetAllAsync(bool hidden = false);
        
        Task<IEnumerable<MaterialItemVM>?> GetMaterialItemVmAsync( bool hidden = false);
        
        public Task<MaterialItemVM?> GetMaterialItemAsync(int id, bool hidden = false);
        
        public Task<int> GetCountAsync(bool hidden = false);
        public Task<SelectList> GetMaterialItemSelectListAsync(int materialCategoryId, int? selectedId = null);

        public Task<bool> AddAsync(MaterialItemVM MaterialItem);
        
        public Task<bool> UpdateAsync(MaterialItemVM MaterialItem);
        
        public Task<bool> DeleteAsync(int id,string currentUserId);
        
        public Task<bool> AnyAsync(int id);
    }
}
