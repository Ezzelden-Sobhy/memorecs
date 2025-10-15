using Microsoft.AspNetCore.Mvc;
using Application.Service.Interface;


namespace Presentation.Controllers
{
    public class AboutController : Controller
    {
        public readonly IAboutUsService  _aboutUsService;

        public AboutController(IAboutUsService  aboutUsService)
        {
            _aboutUsService = aboutUsService;
        }

        public async Task< IActionResult> Index(string language)
        {
            var aboutUsList= await _aboutUsService.GetAboutUsWebVMAsync(language);
            ViewData["AboutUsList"] = aboutUsList;
            return View();
        }
    }
}
