using System.Text.Json;
using Application.Service.Helpers;
using Application.Service.Interface;
using Application.ViewModels.Users;
using Data.Service;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.ActionResults;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers;

[RequiredRoles(nameof(Roles.Admin), nameof(Roles.Distributor))]
public class DistributorCustomersController : Controller
{
    private readonly IDistributorService _distributorService;
    private readonly IDistributorClientService _distributorClientService;

    public DistributorCustomersController(IDistributorService distributorService,
        IDistributorClientService distributorClientService)
    {
        _distributorService = distributorService;
        _distributorClientService = distributorClientService;
    }

    public async Task<IActionResult> Index()
    {
        return View();
    }


    public async Task<IActionResult> Details(string? id = null)
    {
        var isAdmin = User.IsInRole(nameof(Roles.Admin));
        var isDistributor = User.IsInRole(nameof(Roles.Distributor));

        if ((id == null && isAdmin) || (id != null && isDistributor))
        {
            return NotFound();
        }

        var currentUserId = HelperMethods.GetUserId(User);
        id = id ?? currentUserId;

        ViewBag.UserId = id;
        var info = await _distributorService.GetDistributorAsync((string)id);
        return View(info);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateCustomerQrCode([FromForm] DistributorCustomerSettingVM request)
    {
        var allow = await _distributorClientService.ValidateQrCode(request);
        if (!allow)
        {
            return Ok(new { error = "Reference Number already used" });
        }
        
        string encrypted = HelperMethods.Encrypt(request, Config.EncryptKey);
        string qrLink = Uri.EscapeDataString(encrypted);
        var qrCode = $"{Config.Website}/en/account/reg?dc={qrLink}".ToQrCode(4);
        return Ok(new { svg = qrCode });
    }

    [HttpGet]
    public async Task<IActionResult> GetCustomerByCusId(int custId, int distributorId)
    {
        var info = await _distributorClientService.GetCustomerSettings(custId, distributorId);
        return PartialView("_EditCustomerQrCode", info);
    }


    [HttpPost]
    public async Task<IActionResult> LoadTableDistributorClients([FromBody] JqueryDataTablesParameters param,
        int distributorId)
    {
        try
        {
            HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
            var results = await _distributorClientService.GetDistributorClients(param, distributorId);

            return new JsonResult(new JqueryDataTablesResult<DistributorClientViewModel>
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

    public async Task<IActionResult> UsersExcelDistributorClients(int distributorId)
    {
        var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

        var results =
            await _distributorClientService.GetDistributorClients(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param), distributorId);

        return new JqueryDataTablesExcelResult<DistributorClientViewModel>(results.Items, "DistributorClients", "DistributorClients");
    }

    public async Task<IActionResult> UsersPrintTableDistributorClients(int distributorId)
    {
        var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

        var results =
            await _distributorClientService.GetDistributorClients(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param), distributorId);

        return PartialView("_DistributorClientsPrintTable", results.Items);
    }
}