using System.Diagnostics;
using Application.Service.Interface;
using Data.Service;
using Domain.Models.Constants;
using IoC;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Models;

namespace Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly IHomeBannerService _homeBannerService;
    private readonly IBlockService  _blockService;
    private readonly IStepService   _stepService;
    private readonly IConfigurationService    _configurationService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IErrorService _errorService;

    

    private readonly IConfiguration _configuration;


    public HomeController( IConfiguration configuration, IStringLocalizer<SharedResource> localizer, IHomeBannerService homeBannerService, IBlockService blockService, IStepService stepService, IConfigurationService configurationService, IHttpContextAccessor httpContextAccessor, IErrorService errorService)
    {
        _configuration = configuration;
        _localizer = localizer;
        _homeBannerService = homeBannerService;
        _blockService = blockService;
        _stepService = stepService;
        _configurationService = configurationService;
        _httpContextAccessor = httpContextAccessor;
        _errorService = errorService;
    }

    public async Task< IActionResult> Index(string language)
    {
        ViewData["Title"] = _localizer["Home Page"];
        var banner = await _homeBannerService.GetFirstLightBanner(language);
        ViewData["Banner"] = banner;

        var steps = await _stepService.GetLightAsync(language);
        ViewData["Steps"] = steps;

        var configuration = await _configurationService.GetFirstConfigurationAsync(true);
        ViewData["configuration"] = configuration;

        var aboutUs = await _blockService.GetLightBlock(BlockType.AboutUs, language);
        ViewData["AboutUs"] = aboutUs;

        var briefSteps = await _blockService.GetLightBlock(BlockType.BriefSteps, language);
        ViewData["BriefSteps"] = briefSteps;

        return View();
    }

    public IActionResult Redirect()
    {
        return RedirectToAction(nameof(Index), new { language = _configuration["DefaultLanguage"] });
    }
    
    public async Task<IActionResult> Terms(string language)
    {
        var block = await _blockService.GetLightBlock(BlockType.Terms, language);

        ViewData["Block"] = block;

        return View();
        
    }

    
    public async Task<IActionResult> Privacy(string language)
    {
        var block = await _blockService.GetLightBlock(BlockType.Privacy, language);
        ViewData["Block"] = block;
        return View();
    }

    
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
}