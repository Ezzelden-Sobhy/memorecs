using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Expense;
using Application.ViewModels.Treasury;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.Expenses;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.Sales))]

    public class ExpenseController : LoggedControllerBase
    {

        private readonly IExpenseService _expenseService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITreasuryService _treasuryservice;
        private readonly ITreasuryTransactionService _treasuryTransActionservice;
        private readonly IUserService _userService;


        public ExpenseController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IExpenseService expenseService, ITreasuryService treasuryservice, ITreasuryTransactionService treasuryTransActionservice, IUserService userService)
            : base(expenseService, mediator, httpContext, userManager)
        {
            _expenseService = expenseService;
            _userManager = userManager;
            _treasuryservice = treasuryservice;
            _treasuryTransActionservice = treasuryTransActionservice;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {

            if (User.IsInRole(nameof(Roles.Sales)))
            {
                ViewBag.SalesId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            return View(new ExpenseDataTableVM());
        }

        [HttpPost]
        public async Task<IActionResult> LoadDatatable([FromBody] JqueryDataTablesParameters param, ManageTreasuryFilter? filter, string? salesId = null)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));

                bool isSales = User.IsInRole(nameof(Roles.Sales));
                var results = new JqueryDataTablesPagedResults<ExpenseDataTableVM>();


                results = await _expenseService.GetDatatableAsync(param, salesId, filter);

                return new JsonResult(new JqueryDataTablesResult<ExpenseDataTableVM>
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

        // GET: ExpenseController/Create
        public async Task<IActionResult> Create()
        {
            if (User.IsInRole(nameof(Roles.Admin)))
            {
                ViewBag.SalesSelectList = await _userService.GetSalesSelectList();

            }
            else
            {
                ViewBag.CurrentSalesId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }

            return View();
        }

        // POST: ExpenseController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExpenseVM expensevm)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    expensevm.Status = RequestStatus.Pending;
                    expensevm.CreatedById = User.FindFirstValue(ClaimTypes.NameIdentifier);


                    var result = await _expenseService.AddAsync(expensevm);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }
            if (User.IsInRole(nameof(Roles.Admin)))
            {
                ViewBag.SalesSelectList = await _userService.GetSalesSelectList(expensevm.SaLesId);

            }
            else
            {
                ViewBag.CurrentSalesId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            return View(expensevm);

        }

        // GET: ExpenseController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {

            var Expense = await _expenseService.GetExpenseAsync(id);
            if (Expense == null)
                return NotFound();

            if (User.IsInRole(nameof(Roles.Admin)))
            {
                ViewBag.SalesSelectList = await _userService.GetSalesSelectList();

            }
            else
            {
                ViewBag.CurrentSalesId = Expense.SaLesId;
            }


            return View(Expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ExpenseVM Expense)
        {
            if (id != Expense.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    Expense.UpdatedById = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Expense.UpdatedOnUtc = Extantion.AddUtcTime();

                    var result = await _expenseService.UpdateAsync(Expense);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (Exception ex)
                {

                }
            }
            if (User.IsInRole(nameof(Roles.Admin)))
            {
                ViewBag.SalesSelectList = await _userService.GetSalesSelectList();

            }
            else
            {
                ViewBag.CurrentSalesId = Expense.SaLesId;
            }

            return View(Expense);
        }

        public async Task<IActionResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _expenseService.DeleteAsync(id.Value, currentUserId);
            if (result)
            {
                return Json("Removed");
            }
            return Json("Failed");
        }

        [RequiredRoles(nameof(Roles.Admin))]
        public async Task<IActionResult> Canceled(int id)
        {
            try
            {
                var CurrentExpense = await _expenseService.GetExpenseAsync(id);
                if (CurrentExpense != null)
                {
                    CurrentExpense.Status = RequestStatus.Canceled;
                    CurrentExpense.UpdatedOnUtc = Extantion.AddUtcTime();
                    CurrentExpense.UpdatedById = User.FindFirstValue(ClaimTypes.NameIdentifier);

                    var result = await _expenseService.UpdateAsync(CurrentExpense);
                    if (result)
                    {
                        return Json("Removed");
                    }
                }
            }
            catch (Exception ex)
            {
            }



            return Json("Failed");
        }

        [RequiredRoles(nameof(Roles.Admin))]
        public async Task<IActionResult> Approved(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _expenseService.ApproveExpense(id, userId);
            return Json(new { succeeded = result.Succeeded, error = result.Error });
        }

    }
}
