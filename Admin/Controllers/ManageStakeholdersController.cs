using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.StakeHolderTransaction;
using Application.ViewModels.Treasury;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.Stakeholder))]

    public class ManageStakeholdersController : LoggedControllerBase
    {
        private readonly IStakeHolderTransaction _stakeHolderTransaction;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserService _userService;


        public ManageStakeholdersController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IStakeHolderTransaction stakeHolderTransaction, IUserService userService)
            : base(stakeHolderTransaction, mediator, httpContext, userManager)
        {
            _stakeHolderTransaction = stakeHolderTransaction;
            _userManager = userManager;
            _userService = userService;
        }

        public async Task<ActionResult> Index()
        {
            if (User.IsInRole(nameof(Roles.Stakeholder)))
            {
                return RedirectToAction(nameof(Details), new { stakeHolderId = this.User.FindFirstValue(ClaimTypes.NameIdentifier) });
            }
            return View(new UserTableViewModel());
        }


        [HttpPost]
        public async Task<IActionResult> LoadStakeholders([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));


                var results = await _userService.GetUsersDatatable(param, Roles.Stakeholder);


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
        public async Task<IActionResult> Create(string stakeHolderId)
        {

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StakeHolderTransactionVM stakeHolderTransactionVM, string stakeHolderId)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _stakeHolderTransaction.AddAsync(stakeHolderTransactionVM);
                    if (result)
                    {
                        return RedirectToAction(nameof(Details), new { stakeHolderId = stakeHolderTransactionVM.StakeHolderId });

                    }
                }
                catch (Exception ex)
                {
                }

            }


            return View(stakeHolderTransactionVM);

        }




        public async Task<IActionResult> Edit(string stakeHolderId, int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var StakeHolderTransaction = await _stakeHolderTransaction.GetStakeHolderTransactionAsync(id);
            if (StakeHolderTransaction == null)
            {
                return NotFound();

            }

            return View(StakeHolderTransaction);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string stakeHolderId, StakeHolderTransactionVM stakeHolderTransactionVM)
        {
            if (id != stakeHolderTransactionVM.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    stakeHolderTransactionVM.UpdatedById = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var result = await _stakeHolderTransaction.UpdateAsync(stakeHolderTransactionVM);
                    if (result)
                    {
                        return RedirectToAction(nameof(Details), new { stakeHolderId = stakeHolderTransactionVM.StakeHolderId });
                    }

                }
                catch (Exception ex)
                {

                }
            }


            return View(stakeHolderTransactionVM);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _stakeHolderTransaction.DeleteAsync((int)id, currentUserId);
            if (result)
            {
                return Json("Removed");
            }
            return Json("Failed");
        }


        [RequiredRoles(nameof(Roles.Admin))]
        public async Task<JsonResult> Canceled(int id)
        {
            try
            {

                var CurrenStakeHolderTransaction = await _stakeHolderTransaction.GetStakeHolderTransactionAsync(id);
                CurrenStakeHolderTransaction.Status = RequestStatus.Canceled;
                CurrenStakeHolderTransaction.UpdatedById = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var result = await _stakeHolderTransaction.UpdateAsync(CurrenStakeHolderTransaction);
                if (result)
                {
                    return Json("Removed");
                }

            }
            catch (Exception ex)
            {
            }

            return Json("Failed");
        }

        [RequiredRoles(nameof(Roles.Admin))]
        public async Task<JsonResult> Approved(int id)
        {
            try
            {

                var sakeHolderTransaction = await _stakeHolderTransaction.GetStakeHolderTransactionAsync(id);
                sakeHolderTransaction.Status = RequestStatus.Approved;

                sakeHolderTransaction.UpdatedById = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _stakeHolderTransaction.UpdateAsync(sakeHolderTransaction);
                if (result)
                {
                    return Json("Removed");

                }

            }
            catch (Exception ex)
            {
            }


            return Json("Failed");
        }

        public async Task<IActionResult> Details(string stakeHolderId)
        {
            if (string.IsNullOrWhiteSpace(stakeHolderId))
            {
                return NotFound();
            }
            var userDetails = await _userService.GetUserDetailsVM(stakeHolderId);

            if (userDetails == null)
                return NotFound();

            return View(userDetails);
        }

        [HttpPost]
        public async Task<IActionResult> LoadStakeholderTransactions([FromBody] JqueryDataTablesParameters param, string stakeHolderId, ManageTreasuryFilter?filter=null)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));


                var results = await _stakeHolderTransaction.GetDatatableAsync(param, stakeHolderId,filter);


                return new JsonResult(new JqueryDataTablesResult<StakeholderTransactionDatatable>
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
