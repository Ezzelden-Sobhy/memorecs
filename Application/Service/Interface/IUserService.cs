using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Users;
using Domain.Models;
using Domain.Models.Constants;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Interface
{
    public interface IUserService : IService
    {
        #region Dashboard User

        Task<IdentityResultViewModel> AddDashboardUserAsync(RegisterDashboardVM userViewModel, string? currentUserId = null);
        Task<IdentityResultViewModel> UpdateDashboardUserAsync(UpdateDashboardVM userViewModel, string? currentUserId = null);

        #endregion

        
        #region Distributor User

        Task<IdentityResultViewModel> AddDistributorUserAsync(DistributorUserVM userViewModel, string? currentUserId = null);
        Task<IdentityResultViewModel> UpdateDistributorUserAsync(EditDistributorUserVM userViewModel, string? currentUserId = null);
        Task<JqueryDataTablesPagedResults<DistributorViewModel>> GetDistributorsTable(JqueryDataTablesParameters table);

        #endregion

        Task<JqueryDataTablesPagedResults<UserTableViewModel>> GetUsersTable(JqueryDataTablesParameters table, UserType userType = UserType.Dashboard);
        Task<UpdateDashboardVM?> GetDashboardUserAsync(string id);
        Task<EditDistributorUserVM?> GetDistributorAsync(string id);
        Task<bool> AnyAsync(string id);
        Task<bool> LockUserAsync(string id);
        Task<UserDetailsVM?> GetUserDetailsVM(string id);
        Task<JqueryDataTablesPagedResults<UserTableViewModel>> GetUsersDatatable(JqueryDataTablesParameters table, Roles? role = null);
        Task<SelectList> GetSalesSelectList(string? selectedValue = null);
    }
}
