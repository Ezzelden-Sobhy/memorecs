using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Context;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation
{
    public class RoleService : ServiceBase<Role>, IRoleService
    {

        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly WriteDbContext _context;
        private readonly ReadDBContext _read;
        private readonly IMapper _mapper;

        public RoleService(RoleManager<ApplicationRole> roleManager, WriteDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager, ReadDBContext read)
        {
            _roleManager = roleManager;
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _read = read;
        }

        public async Task<bool> AddAsync(RoleVM role)
        {
            try
            {
                var roleMapped = _mapper.Map<RoleVM, ApplicationRole>(role);
                roleMapped.Id = Guid.NewGuid().ToString();
                roleMapped.NormalizedName = role.Name.ToUpper();
                var result = await _roleManager.CreateAsync(roleMapped);
                return result.Succeeded;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            try
            {
                var role = await _context.Roles.Where(e => e.Id == id)
                    .FirstOrDefaultAsync();
                var roleInUse = await _read.UserRoles.AnyAsync(e => e.RoleId == id);
                if (role != null && !roleInUse)
                {
                    var result = await _roleManager.DeleteAsync(role);
                    return result.Succeeded;
                }

            }
            catch (Exception ex)
            {
            }
            return false;

        }
        public async Task<bool> AnyAsync(string id)
        {
            return await _context.Roles.AnyAsync(e => e.Id == id);
        }
        public async Task<bool> Any()
        {
            return await _context.Roles.AnyAsync();
        }
        public async Task<MultiSelectList> GetMultiSelectListRolesAsync(List<string>? selectedIds = null)
        {
            return new MultiSelectList(await GetAllAsync(), "Id", "Name", selectedIds);
        }
        public async Task<List<string>> GetUserRoles(string userId)
        {
            return await _read.UserRoles.Where(e => e.UserId == userId).Select(e => e.RoleId).ToListAsync();
        }

        public async Task<RoleVM?> GetAsync(string id)
        {
            return await _context.Roles.Where(e => e.Id == id)
                .ProjectTo<RoleVM>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<List<ApplicationRole>> GetAllAsync()
        {
            return await _read.Roles.OrderByDescending(e => e.Id).ToListAsync();
        }

        public async Task<bool> UpdateAsync(RoleVM role)
        {
            try
            {
                var result = await _context.Roles.Where(e => e.Id == role.Id.ToString()).FirstOrDefaultAsync();

                if (result != null)
                {
                    result.Name = role.Name;
                    result.NormalizedName = role.Name.ToUpper();
                    await _context.SaveChangesAsync();

                    return true;
                }

            }
            catch (Exception ex)
            {
            }
            return false;

        }

        public async Task<(bool, string)> ChangeUserRole(string userId, List<string>? newRoles)
        {
            string? msg;
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                msg = "User not found.";
                PushLog(Message(CommandResultType.UpdateFailed) + "\n" + msg);
                return (false, msg);
            }

            var userCurrentRoles = await _userManager.GetRolesAsync(user);

            // Check if the user currently has the Admin role
            if (userCurrentRoles.Contains("Admin"))
            {
                // Check if the new roles don't have the Admin role
                if (!newRoles.Contains("Admin"))
                {
                    // Check if there's any other user with the Admin role
                    var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
                    if (adminUsers.Count <= 1)// only current user has the Admin role
                    {
                        msg = "Can't remove the last Admin from its role.";
                        PushLog(Message(CommandResultType.UpdateFailed) + "\n" + msg);
                        return (false, msg);
                    }
                }
            }

            // Update user roles
            var result = await _userManager.RemoveFromRolesAsync(user, userCurrentRoles);
            if (!result.Succeeded)
            {
                msg = "Failed to remove user from current roles.";
                PushLog(Message(CommandResultType.UpdateFailed) + "\n" + msg);

                return (false, msg);
            }

            var selectedRoles = await _roleManager.Roles.Where(e => newRoles != null && newRoles.Count > 0 && (newRoles.Contains(e.Id))).Select(e => e.Name).ToListAsync();
            if (selectedRoles.Any())
            {
                var resultRoles = await _userManager.AddToRolesAsync(user, selectedRoles!.ToArray<string>());
                msg = !resultRoles.Succeeded ? "Failed to add user to new roles." : "User roles updated successfully.";
                PushLog(Message(!resultRoles.Succeeded ? CommandResultType.UpdateFailed : CommandResultType.UpdateSuccess) + "\n" + msg);
                return !resultRoles.Succeeded ? (false, msg) : (true, msg);

            }
            if (newRoles is { Count: > 0 })
            {
                var createRoles = newRoles.Select(roleName => new IdentityRole
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = roleName,
                    NormalizedName = roleName.ToUpper()
                })
                    .ToList();

                if (!createRoles.Any())
                {
                    msg = "Failed to add user to new roles.";
                    PushLog(Message(CommandResultType.UpdateFailed) + "\n" + msg);
                    return (false, msg);
                }

                foreach (var role in createRoles)
                {
                    var roleExist = await _roleManager.RoleExistsAsync(role.Name);
                    if (!roleExist)
                    {
                        var resultRole = await _roleManager.CreateAsync(new ApplicationRole()
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = role.Name,
                            NormalizedName = role.NormalizedName
                        });

                    }
                }

                var resultRoles = await _userManager.AddToRolesAsync(user, createRoles.Select(e => e.Name).ToList());

                msg = !resultRoles.Succeeded ? "Failed to add user to new roles." : "User roles updated successfully.";
                PushLog(Message(!resultRoles.Succeeded ? CommandResultType.UpdateFailed : CommandResultType.UpdateSuccess) + "\n" + msg);
                return !resultRoles.Succeeded ? (false, msg) : (true, msg);


            }
            var defaultRole = await _roleManager.Roles.Where(e => e.Name == "User").Select(e => e.Name).FirstOrDefaultAsync();
            if (defaultRole != null)
            {
                var resultRole = await _userManager.AddToRoleAsync(user, defaultRole);
                msg = !resultRole.Succeeded ? "Failed to add user to new roles." : "User roles updated successfully.";
                PushLog(Message(!resultRole.Succeeded ? CommandResultType.UpdateFailed : CommandResultType.UpdateSuccess) + "\n" + msg);
                return !resultRole.Succeeded ? (false, msg) : (true, msg);

            }
            else
            {
                var createRole = new ApplicationRole
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "User",
                    NormalizedName = "USER"
                };
                var resultRole = await _roleManager.CreateAsync(createRole);
                if (resultRole.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, createRole.Name);
                }
                msg = !resultRole.Succeeded ? "Failed to add user to new roles." : "User roles updated successfully.";
                PushLog(Message(!resultRole.Succeeded ? CommandResultType.UpdateFailed : CommandResultType.UpdateSuccess) + "\n" + msg);
                return !resultRole.Succeeded ? (false, msg) : (true, msg);

            }

            msg = "Failed to add user to new roles.";
            PushLog(Message(CommandResultType.UpdateFailed) + "\n" + msg);
            return (false, msg);

        }

        public async Task<List<RoleVM>> GetAllRoleVMAsync()
        {
            return await _context.Roles
                .ProjectTo<RoleVM>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

    }
}
