using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.LoginsHistory;
using Application.ViewModels.Users;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.ActionResults;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Security.Claims;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin))]
    public class UsersController : LoggedControllerBase
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly ILogService _logService;
        private readonly ILoginHistoryService _loginHistoryService;

        public UsersController(IUserService userService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IRoleService roleService, ILogService logService, ILoginHistoryService loginHistoryService)
            : base(userService, mediator, httpContext, userManager)
        {
            _userService = userService;
            _roleService = roleService;
            _logService = logService;
            _loginHistoryService = loginHistoryService;
        }



        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param, UserType userType = UserType.Dashboard)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _userService.GetUsersTable(param, userType);

                return new JsonResult(new JqueryDataTablesResult<UserTableViewModel>
                {
                    Draw = param.Draw,
                    Data = results.Items,
                    RecordsFiltered = results.TotalSize,
                    RecordsTotal = results.TotalSize
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }

        
        
        [HttpPost]
        public async Task<IActionResult> LoadTableDistributor([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _userService.GetDistributorsTable(param);

                return new JsonResult(new JqueryDataTablesResult<DistributorViewModel>
                {
                    Draw = param.Draw,
                    Data = results.Items,
                    RecordsFiltered = results.TotalSize,
                    RecordsTotal = results.TotalSize
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }

        public async Task<IActionResult> UsersExcelDistributor()
        {

            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _userService.GetDistributorsTable(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return new JqueryDataTablesExcelResult<DistributorViewModel>(results.Items, "Distributors", "Distributors");
        }

        public async Task<IActionResult> UsersPrintTableDistributor()
        {
            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _userService.GetDistributorsTable(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return PartialView("_DistributorsPrintTable", results.Items);
        }

        
        public async Task<IActionResult> UsersExcel(UserType userType = UserType.Dashboard)
        {

            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _userService.GetUsersTable(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param), userType);

            return new JqueryDataTablesExcelResult<UserTableViewModel>(results.Items, "Users", "Users");
        }

        public async Task<IActionResult> UsersPrintTable(UserType userType = UserType.Dashboard)
        {
            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _userService.GetUsersTable(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param), userType);

            return PartialView("_UsersPrintTable", results.Items);
        }

        #region Dashboard Users

        public IActionResult Index()
        {
            return View(new UserTableViewModel());
        }

        public async Task<IActionResult> Create()
        {
            ViewData["Roles"] = await _roleService.GetMultiSelectListRolesAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegisterDashboardVM model)
        {
            if (ModelState.IsValid)
            {

                //get currentUserid  from userManager
                var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

                var result = await _userService.AddDashboardUserAsync(model, currentUserId: currentUserId);

                if (result.Succeeded)
                {

                    return RedirectToAction(nameof(Index));
                }

                AddErrors(result);
            }
            ViewData["Roles"] = await _roleService.GetMultiSelectListRolesAsync(model.Role);

            return View(model);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }
            var user = await _userService.GetDashboardUserAsync(id);
            if (user == null)
            {
                return NotFound();

            }
            var userRoles = await _roleService.GetUserRoles(id);
            ViewData["Roles"] = await _roleService.GetMultiSelectListRolesAsync(userRoles);

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UpdateDashboardVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

                    var result = await _userService.UpdateDashboardUserAsync(model, currentUserId: currentUserId);

                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    AddErrors(result);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsUserExist(model.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["Roles"] = await _roleService.GetMultiSelectListRolesAsync(model.Role);

            return View(model);
        }

        #endregion



        
        #region Distributor Users

        public IActionResult Distributors()
        {
            return View(new DistributorViewModel());
        }

        public async Task<IActionResult> CreateDistributor()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDistributor(DistributorUserVM model)
        {
            if (ModelState.IsValid)
            {

                var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

                var result = await _userService.AddDistributorUserAsync(model, currentUserId: currentUserId);

                if (result.Succeeded)
                {

                    return RedirectToAction(nameof(Distributors));
                }

                AddErrors(result);
            }

            return View(model);
        }

        public async Task<IActionResult> EditDistributor(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }
            var user = await _userService.GetDistributorAsync(id);
            if (user == null)
            {
                return NotFound();

            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDistributor(string id, EditDistributorUserVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

                    var result = await _userService.UpdateDistributorUserAsync(model, currentUserId: currentUserId);

                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(Distributors));
                    }
                    AddErrors(result);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsUserExist(model.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(model);
        }

        #endregion



        #region Utilities

        private void AddErrors(IdentityResultViewModel result)
        {
            if (result.Errors != null)
                foreach (var error in result.Errors.Where(e => e.Description != null))
                {
                    if (error.Description != null)
                        ModelState.AddModelError(error.Code, error.Description);
                }
        }

        public async Task<bool> IsUserExist(string id)
        {
            return await _userService.AnyAsync(id);
        }
        public async Task<JsonResult> SwitchActivity(string? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _userService.LockUserAsync(id);
            return Json(result ? "Success" : "Failed");
        }


        #endregion

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }
            var userDetails = await _userService.GetUserDetailsVM(id);

            if (userDetails == null)
                return NotFound();

            return View(userDetails);
        }


        [HttpPost]
        public async Task<IActionResult> LoadLogsHistory([FromBody] JqueryDataTablesParameters param, string id)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _logService.GetLogs(param, id);

                return new JsonResult(new JqueryDataTablesResult<LogViewModel>
                {
                    Draw = param.Draw,
                    Data = results.Items,
                    RecordsFiltered = results.TotalSize,
                    RecordsTotal = results.TotalSize
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }


        public async Task<IActionResult> LogsHistoryExcel(string id)
        {

            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _logService.GetLogs(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param), id);

            return new JqueryDataTablesExcelResult<LogViewModel>(results.Items, "Logs", "Logs");
        }

        public async Task<IActionResult> LogsHistoryPrintTable(string id)
        {
            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _logService.GetLogs(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param), id);

            return PartialView("_LogsHistoryPrintTable", results.Items);
        }

        [HttpPost]
        public async Task<IActionResult> LoadLoginsHistory([FromBody] JqueryDataTablesParameters param, string id)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _loginHistoryService.GetDatatable(param, id);

                return new JsonResult(new JqueryDataTablesResult<LoginHistoryDatatable>
                {
                    Draw = param.Draw,
                    Data = results.Items,
                    RecordsFiltered = results.TotalSize,
                    RecordsTotal = results.TotalSize
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }
    }
}
