using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Users;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Service;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Distributor;
using Domain.Models.ManageUser;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class UserService : ServiceBase<ApplicationUser>, IUserService
    {
        private readonly IMapper _mapper;
        private readonly GetHeaders _getHeaders;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRoleService _roleService;
        private readonly IDistributorService _distributorService;

        public UserService(IMapper mapper, UserManager<ApplicationUser> userManager, IRoleService roleService,
            GetHeaders getHeaders, IDistributorService distributorService)
        {
            _mapper = mapper;
            _userManager = userManager;
            _roleService = roleService;
            _getHeaders = getHeaders;
            _distributorService = distributorService;
        }


        #region Dashboard User

        public async Task<JqueryDataTablesPagedResults<UserTableViewModel>> GetUsersTable(
            JqueryDataTablesParameters table, UserType userType = UserType.Dashboard)
        {
            try
            {
                try
                {
                    IQueryable<ApplicationUser> query = _userManager.Users
                        .Where(e => !Config.HiddenUsers().Contains(e.Id) && e.UserInfo.UserType == userType)
                        .AsNoTracking();

                    query = SearchOptionsProcessor<UserTableViewModel, ApplicationUser>.Apply(query, table.Columns);
                    query = SortOptionsProcessor<UserTableViewModel, ApplicationUser>.Apply(query, table);

                    if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
                    {
                        var q = table.Search.Value;
                        query = query.Where(e =>
                            e.Email!.ToLower().Contains(q)
                            ||
                            e.UserInfo.FullName.ToLower().Contains(q) ||
                            e.UserInfo.Mobile.ToLower().Contains(q) ||
                            e.UserInfo.NationalID.ToLower().Contains(q)
                        );
                    }

                    var size = await query.CountAsync();

                    var items = await query
                        .AsNoTracking()
                        .Skip(table.Start / table.Length * table.Length)
                        .Take(table.Length)
                        .ProjectTo<UserTableViewModel>(_mapper.ConfigurationProvider)
                        .ToArrayAsync();

                    return new JqueryDataTablesPagedResults<UserTableViewModel>
                    {
                        Items = items,
                        TotalSize = size
                    };
                }
                catch (Exception ex)
                {
                }

                return new JqueryDataTablesPagedResults<UserTableViewModel>
                {
                    TotalSize = 0
                };
            }
            catch (Exception e)
            {
            }

            return null;
        }


        public async Task<JqueryDataTablesPagedResults<DistributorViewModel>> GetDistributorsTable(
            JqueryDataTablesParameters table)
        {
            try
            {
                try
                {
                    IQueryable<ApplicationUser> query = _userManager.Users.Where(e =>
                            !Config.HiddenUsers().Contains(e.Id) && e.UserInfo.UserType == UserType.Distributor)
                        .AsNoTracking();

                    query = SearchOptionsProcessor<DistributorViewModel, ApplicationUser>.Apply(query, table.Columns);
                    query = SortOptionsProcessor<DistributorViewModel, ApplicationUser>.Apply(query, table);

                    if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
                    {
                        var q = table.Search.Value;
                        query = query.Where(e =>
                            e.Email!.ToLower().Contains(q)
                            ||
                            e.UserInfo.FullName.ToLower().Contains(q) ||
                            e.UserInfo.Mobile.ToLower().Contains(q) ||
                            e.UserInfo.NationalID.ToLower().Contains(q)
                        );
                    }

                    var size = await query.CountAsync();

                    var items = await query
                        .AsNoTracking()
                        .Skip(table.Start / table.Length * table.Length)
                        .Take(table.Length)
                        .ProjectTo<DistributorViewModel>(_mapper.ConfigurationProvider)
                        .ToArrayAsync();

                    return new JqueryDataTablesPagedResults<DistributorViewModel>
                    {
                        Items = items,
                        TotalSize = size
                    };
                }
                catch (Exception ex)
                {
                }

                return new JqueryDataTablesPagedResults<DistributorViewModel>
                {
                    TotalSize = 0
                };
            }
            catch (Exception e)
            {
            }

            return null;
        }

        public async Task<IdentityResultViewModel> AddDashboardUserAsync(RegisterDashboardVM userViewModel,
            string? currentUserId = null)
        {
            var emailExist = await UserEmailExist(userViewModel.Email);
            if (!emailExist.Succeeded)
                return emailExist;

            if (userViewModel.UserInfo == null)
                return new IdentityResultViewModel();

            var userInfo = _mapper.Map<UserInfoVM, UserInfo>(userViewModel.UserInfo);

            ApplicationUser userModel = new ApplicationUser
            {
                UserName = userViewModel.Email + Guid.NewGuid().ToString(),

                UserInfo = userInfo,
                Email = userViewModel.Email,
                Active = true,
                EmailConfirmed = true,
                CreatedOnUtc = Extantion.AddUtcTime(),
                UpdatedOnUtc = Extantion.AddUtcTime(),
                CreatedById = currentUserId,
            };

            IdentityResult result = await _userManager.CreateAsync(userModel, userViewModel.Password);

            if (result.Succeeded)
            {
                PushLog(Message(CommandResultType.CreationSuccess));

                await _getHeaders.UserHeaders(userModel, false);
                await _roleService.ChangeUserRole(userModel.Id, userViewModel.Role);
            }

            var resultModel = _mapper.Map<IdentityResult, IdentityResultViewModel>(result);
            resultModel.UserId = userModel.Id;
            return resultModel;
        }

        public async Task<IdentityResultViewModel> UpdateDashboardUserAsync(UpdateDashboardVM userViewModel,
            string? currentUserId = null)
        {
            var emailExist = await UserEmailExist(userViewModel.Email, userViewModel.Id);
            if (!emailExist.Succeeded)
                return emailExist;

            try
            {
                var user = await GetUserAsync(userViewModel.Id);
                if (user != null && userViewModel.UserInfo != null)
                {
                    var userProfile = _mapper.Map<UserInfoVM, UserInfo>(userViewModel.UserInfo);
                    user.UserInfo = userProfile;
                    user.Email = userViewModel.Email;
                    user.UpdatedById = currentUserId;

                    var result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        await ResetPassword(user, userViewModel.Password);
                        await _roleService.ChangeUserRole(user.Id, userViewModel.Role);
                    }

                    var resultModel = _mapper.Map<IdentityResult, IdentityResultViewModel>(result);
                    resultModel.UserId = user.Id;
                    return resultModel;
                }
            }
            catch (Exception ex)
            {
            }

            return new IdentityResultViewModel() { Succeeded = false };
        }

        public async Task<UpdateDashboardVM?> GetDashboardUserAsync(string id)
        {
            return await _userManager.Users.Where(e => e.Id == id && !e.Deleted)
                .ProjectTo<UpdateDashboardVM>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        #endregion


        #region Distributor User

        public async Task<EditDistributorUserVM?> GetDistributorAsync(string id)
        {

            return await _distributorService.GetDistributorAsync(id);
        }

        public async Task<IdentityResultViewModel> AddDistributorUserAsync(DistributorUserVM userViewModel,
            string? currentUserId = null)
        {
            var emailExist = await UserEmailExist(userViewModel.Email);
            if (!emailExist.Succeeded)
                return emailExist;

            if (userViewModel.UserInfo == null || userViewModel.Distributor == null)
                return new IdentityResultViewModel();

            var userInfo = _mapper.Map<UserInfoVM, UserInfo>(userViewModel.UserInfo);
            userInfo.UserType = UserType.Distributor;
            var distributor = _mapper.Map<DistributorSettingVM, Distributor>(userViewModel.Distributor);

            ApplicationUser userModel = new ApplicationUser
            {
                UserName = userViewModel.Email + Guid.NewGuid().ToString(),
                UserInfo = userInfo,
                Email = userViewModel.Email,
                Active = true,
                EmailConfirmed = true,
                CreatedOnUtc = Extantion.AddUtcTime(),
                UpdatedOnUtc = Extantion.AddUtcTime(),
                CreatedById = currentUserId,
            };

            IdentityResult result = await _userManager.CreateAsync(userModel, userViewModel.Password);

            if (result.Succeeded)
            {
                PushLog(Message(CommandResultType.CreationSuccess));
                distributor.UserId = userModel.Id;
                await _distributorService.AddAsync(distributor);
                await _getHeaders.UserHeaders(userModel, false);
                await _roleService.ChangeUserRole(userModel.Id, userViewModel.Role);
            }

            var resultModel = _mapper.Map<IdentityResult, IdentityResultViewModel>(result);
            resultModel.UserId = userModel.Id;
            return resultModel;
        }

        public async Task<IdentityResultViewModel> UpdateDistributorUserAsync(EditDistributorUserVM userViewModel,
            string? currentUserId = null)
        {
            var emailExist = await UserEmailExist(userViewModel.Email, userViewModel.Id);
            if (!emailExist.Succeeded)
                return emailExist;

            try
            {
                var user = await GetUserAsync(userViewModel.Id);
                if (user != null && userViewModel is { UserInfo: not null, Distributor: not null })
                {
                    var userProfile = _mapper.Map<UserInfoVM, UserInfo>(userViewModel.UserInfo);
                    userProfile.UserType = UserType.Distributor;
                    var distributor = _mapper.Map<DistributorSettingVM, Distributor>(userViewModel.Distributor);
                    user.UserInfo = userProfile;
                    user.Email = userViewModel.Email;
                    user.UpdatedById = currentUserId;
                    distributor.UserId = user.Id;
                    var result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {
                        if (distributor.Id > 0)
                        {
                            await _distributorService.UpdateAsync(distributor);
                        }
                        else
                        {
                            await _distributorService.AddAsync(distributor);
                        }

                        PushLog(Message(CommandResultType.UpdateSuccess));
                        await ResetPassword(user, userViewModel.Password);
                    }

                    var resultModel = _mapper.Map<IdentityResult, IdentityResultViewModel>(result);
                    resultModel.UserId = user.Id;
                    return resultModel;
                }
            }
            catch (Exception ex)
            {
            }

            return new IdentityResultViewModel() { Succeeded = false };
        }

        #endregion

        #region Utilties

        private async Task<ApplicationUser?> GetUserAsync(string id)
        {
            return await _userManager.Users.Where(e => e.Id == id && !e.Deleted).FirstOrDefaultAsync();
        }

        public async Task<bool> AnyAsync(string id)
        {
            return await _userManager.Users.AnyAsync(e => e.Id == id && !e.Deleted);
        }

        public async Task<bool> LockUserAsync(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    user.Active = !user.Active;
                    user.UpdatedOnUtc = Extantion.AddUtcTime();

                    var result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {
                        PushLog(Message(user.Active
                            ? CommandResultType.UnLockUserSuccess
                            : CommandResultType.LockUserSuccess));
                    }
                    else
                    {
                        PushLog(Message(user.Active
                            ? CommandResultType.UnLockUserFailed
                            : CommandResultType.LockUserFailed));
                    }

                    return result.Succeeded;
                }
            }
            catch (Exception e)
            {
            }

            return false;
        }

        async Task ResetPassword(ApplicationUser user, string? password = null)
        {
            if (!String.IsNullOrWhiteSpace(password))
            {
                var userToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                if (!String.IsNullOrWhiteSpace(userToken))
                {
                    await _userManager.ResetPasswordAsync(user, userToken, password);
                }
            }
        }

        async Task<IdentityResultViewModel> UserEmailExist(string email, string? userId = null)
        {
            var identityResultViewModel = new IdentityResultViewModel();
            var errorList = new List<ErrorRequestViewModel>();
            var userMobileIsExist = await _userManager.Users.AsNoTracking()
                .Where(e => (userId == null || e.Id != userId) && (e.Email == email)).Select(e => e.Email)
                .FirstOrDefaultAsync();
            if (userMobileIsExist != null)
            {
                identityResultViewModel.Succeeded = false;
                errorList.Add(new ErrorRequestViewModel
                {
                    Code = "Email",
                    Description = "This email already exist!"
                });
                identityResultViewModel.Errors = errorList;
                return identityResultViewModel;
            }

            return new IdentityResultViewModel() { Succeeded = true };
        }

        #endregion


        public async Task<UserDetailsVM?> GetUserDetailsVM(string id)
        {
            return await _userManager.Users.Where(e => e.Id == id && !e.Deleted)
                .ProjectTo<UserDetailsVM>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<JqueryDataTablesPagedResults<UserTableViewModel>> GetUsersDatatable(
            JqueryDataTablesParameters table, Roles? role = null)
        {
            try
            {
                IQueryable<ApplicationUser> query = _userManager.Users
                    .Where(e => (role == null || e.UserRoles.Any(c => c.Role.Name == role.Value.ToString())))
                    .AsNoTracking();

                query = SearchOptionsProcessor<UserTableViewModel, ApplicationUser>.Apply(query, table.Columns);
                query = SortOptionsProcessor<UserTableViewModel, ApplicationUser>.Apply(query, table);

                if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
                {
                    var q = table.Search.Value;
                    query = query.Where(e =>
                        e.Email!.ToLower().Contains(q)
                        ||
                        e.UserInfo.FullName.ToLower().Contains(q) ||
                        e.UserInfo.Mobile.ToLower().Contains(q) ||
                        e.UserInfo.NationalID.ToLower().Contains(q)
                    );
                }

                var size = await query.CountAsync();

                var items = await query
                    .AsNoTracking()
                    .Skip(table.Start / table.Length * table.Length)
                    .Take(table.Length)
                    .ProjectTo<UserTableViewModel>(_mapper.ConfigurationProvider)
                    .ToArrayAsync();

                return new JqueryDataTablesPagedResults<UserTableViewModel>
                {
                    Items = items,
                    TotalSize = size
                };
            }
            catch (Exception ex)
            {
            }

            return new JqueryDataTablesPagedResults<UserTableViewModel>
            {
                TotalSize = 0
            };
        }


        public async Task<SelectList> GetSalesSelectList(string? selectedValue = null)
        {
            var sales = await _userManager.Users
                .AsNoTracking()
                .Where(c => c.Active && c.UserRoles.Any(s => s.Role.Name == nameof(Roles.Sales)))
                .Select(c => new
                {
                    c.Id,
                    c.Email
                })
                .ToListAsync();
            return new SelectList(sales, "Id", "Email", selectedValue);
        }
    }
}