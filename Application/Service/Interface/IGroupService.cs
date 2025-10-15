using Application.Service.Interface.Base;
using Application.ViewModels.Group;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Interface
{
    public interface IGroupService : IService
    {
        public Task<IEnumerable<GroupVM>> GetAllAsync(int partnerId,bool hidden = false);
        
        Task<IEnumerable<GroupLightVM>?> GetGroupVmAsync(int partnerId , bool hidden = false);
        
        public Task<GroupVM?> GetGroupAsync(int id, bool hidden = false);
        
        public Task<SelectList> GetGroupSelectListAsync(int partnerId ,int? selectedId = null);

        public Task<(bool, int)> AddAsync(GroupVM Group);
        
        public Task<int> GetCountAsync(bool hidden = false);

        public Task<bool> UpdateAsync(GroupVM Group);
        
        public Task<bool> DeleteAsync(int id,string currentUserId);
        
        public Task<bool> AnyAsync(int id);
    }
}
