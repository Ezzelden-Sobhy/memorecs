using Admin.Controllers.Base;
using Application.Service.Interface;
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
    [RequiredRoles(nameof(Roles.Admin))]
    public class ManageTreasuryController : LoggedControllerBase
    {

        private readonly ITreasuryTransactionService _treasuryTransactionService;
        private readonly ITreasuryService _treasuryService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ManageTreasuryController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ITreasuryTransactionService treasuryTransactionService, ITreasuryService treasuryService)
            : base(treasuryService, mediator, httpContext, userManager)
        {

            _userManager = userManager;
            _treasuryTransactionService = treasuryTransactionService;
            _treasuryService = treasuryService;
        }



        public async Task<IActionResult> Index()
        {
            var treasuryInfo = await _treasuryService.GetTreasuryInfoVMAsync();
            return View(treasuryInfo);
        }

        [HttpPost]
        public async Task<IActionResult> LoadTransactionsDatatable([FromBody] JqueryDataTablesParameters param, ManageTreasuryFilter? filter = null)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));


                var results = await _treasuryTransactionService.GetDatatableAsync(param, filter);


                return new JsonResult(new JqueryDataTablesResult<TreasuryTransactionDatatableVM>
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


        public async Task<IActionResult> Create()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CreateTransactionVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.CreatedById = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var result = await _treasuryService.AddAmount(model);
                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, result.Error);
                    }

                }
                catch (Exception ex)
                {
                }
            }

            return View(model);
        }
    }
}