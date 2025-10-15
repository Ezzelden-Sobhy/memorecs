using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Invoices;
using Application.ViewModels.InvoiceTransactions;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Admin.Controllers;

[RequiredRoles(nameof(Roles.Admin), nameof(Roles.ManageInvoices), nameof(Roles.Sales))]
public class InvoiceTransactionsController : LoggedControllerBase
{
    private readonly IInvoiceTransactionService _invoiceTransactionService;
    private readonly IWarehouseTreasuryTransactionService _warehouseTreasuryTransactionService;
    private readonly ITreasuryTransactionService _treasuryTransactionService;
    private readonly IInvoiceService _invoiceService;
    public InvoiceTransactionsController(IMediator mediator, UserManager<ApplicationUser> userManager,
        IHttpContextAccessor httpContext, IInvoiceTransactionService invoiceTransactionService, IWarehouseTreasuryTransactionService warehouseTreasuryTransactionService, ITreasuryTransactionService treasuryTransactionService, IInvoiceService invoiceService)
        : base(invoiceTransactionService, mediator, httpContext, userManager)
    {
        _invoiceTransactionService = invoiceTransactionService;
        _warehouseTreasuryTransactionService = warehouseTreasuryTransactionService;
        _treasuryTransactionService = treasuryTransactionService;
        _invoiceService = invoiceService;
    }

    public async Task<IActionResult> Index(int invoiceId)
    {
        ViewData["InvocieId"] = invoiceId;
        var invoiceTransactionInfo = await _invoiceService.GetInvoiceTransactionInfoVM(invoiceId);

        if (invoiceTransactionInfo == null)
            return NotFound();

        return View(invoiceTransactionInfo);
    }

    public async Task<IActionResult> Create(int invoiceId)
    {
        ViewBag.InvocieId = invoiceId;
        var invoicePaymentSummaryVM = await _invoiceService.GetInvoicePaymentSummaryVM(invoiceId);

        if (invoicePaymentSummaryVM is null)
            return NotFound();

        ViewBag.InvoicePaymentSummary = invoicePaymentSummaryVM;

        return View();
    }

    // POST: CountryController/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Create(int invoiceId, CreateInvoiceTransactionVM model)
    {

        model.CreatedById = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (ModelState.IsValid)
        {
            try
            {
                var payResult = await _invoiceService.PayPartialInvoiceAsync(new InvoiceForPayVM
                {
                    Id = model.InvoiceId,
                    PaidAmount = model.Amount,
                    CreatedById = model.CreatedById,
                    Type = model.Type,
                    Note = model.Note
                });

                if (payResult.Succeeded)
                {
                    return RedirectToAction(nameof(Index), new { invoiceId });
                }

                ModelState.AddModelError(string.Empty, payResult.Error);

            }
            catch (Exception ex)
            {
            }

        }

        var invoicePaymentSummaryVM = await _invoiceService.GetInvoicePaymentSummaryVM(invoiceId);

        if (invoicePaymentSummaryVM is null)
            return NotFound();

        ViewBag.InvoicePaymentSummary = invoicePaymentSummaryVM;

        return View(model);

    }
}
