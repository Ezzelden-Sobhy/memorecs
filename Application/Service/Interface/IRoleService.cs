using Application.Service.Interface.Base;

using Domain.Models;

using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Interface
{
    public interface IRoleService : IService
    {
        Task<List<ApplicationRole>> GetAllAsync();
        Task<RoleVM?> GetAsync(string id);
        Task<bool> AddAsync(RoleVM role);
        Task<bool> UpdateAsync(RoleVM role);
        Task<bool> DeleteAsync(string id);
        Task<bool> AnyAsync(string id);
        Task<bool> Any();
        Task<MultiSelectList> GetMultiSelectListRolesAsync(List<string>? selectedIds = null);
        Task<List<string>> GetUserRoles(string userId);
        Task<(bool, string)> ChangeUserRole(string userId, List<string>? newRoles);
        Task<List<RoleVM>> GetAllRoleVMAsync();
    }
}
