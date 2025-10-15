using Application.Service.Interface;
using Application.ViewModels;
using Data.Service;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Admin.Controllers;

[AllowAnonymous]
[Route("hc")]
public class HCController : Controller
{
    public IActionResult Index()
    {

        return Ok("Ok");
    }
}


[RequiredRoles(nameof(Roles.Admin), nameof(Roles.ManageWarehouses), nameof(Roles.ManageInvoices), nameof(Roles.WebEditor), nameof(Roles.Sales), nameof(Roles.Stakeholder))]
public class HomeController : Controller
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IErrorService _errorService;
    private readonly IAdminHomeService _adminHomeService;
    private readonly IChartsService _chartsService;
    public HomeController(IHttpContextAccessor httpContextAccessor, IErrorService errorService, IChartsService chartsService, IAdminHomeService adminHomeService)
    {

        _httpContextAccessor = httpContextAccessor;
        _errorService = errorService;
        _chartsService = chartsService;
        _adminHomeService = adminHomeService;
    }

    public async Task<IActionResult> Index()
    {
        if (User.IsInRole(nameof(Roles.Admin)))
        {
            return RedirectToAction(nameof(Dashboard));
        }
        return View();
    }


    public async Task<IActionResult> Dashboard()
    {
        var blocks = await _adminHomeService.GetAdminHomeVM();
        return View(blocks);
    }


    // public IActionResult GenerateKey(int maxSize = 10)
    // {
    //     return Ok(HelperMethods.GenerateKey(maxSize));
    // }

    // public IActionResult GenerateQRCode()
    // {
    //     var uniqueIdentifier = Guid.NewGuid().ToString();
    //     var groupId = 1;
    //     var partnerId = 1;
    //     return Content(QrCodeHandler.GenerateSecureQrCode( partnerId , groupId, uniqueIdentifier), "image/svg+xml");
    //     
    // }

    // public IActionResult DecryptQrCode(string encryptedData)
    // {
    //     return Ok(QrCodeHandler.DecryptQrCode( encryptedData));
    // }
    //


    [Route("Error")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Error()

    {
        //return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        // Get the details of the exception that occurred
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        if (exceptionFeature != null)
        {
            // Get which route the exception occurred at
            string routeWhereExceptionOccurred = exceptionFeature.Path;

            // Get the exception that occurred
            Exception exceptionThatOccurred = exceptionFeature.Error;

            var ip = Config.GetIpAddress(_httpContextAccessor);
            await _errorService.AddAsync(exceptionThatOccurred, ip, routeWhereExceptionOccurred);

        }

        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    }



    public async Task<IActionResult> LoadCharts(string startDate, string endDate)
    {
        var result = await _chartsService.GetCharts(DateTime.Parse(startDate), DateTime.Parse(endDate));
        return Json(result);
    }


}