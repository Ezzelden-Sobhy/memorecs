using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.AboutUs;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.WebEditor))]
    public class AboutUsController : LoggedControllerBase
    {
        private readonly IAboutUsService _aboutUsService;


        public AboutUsController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IAboutUsService aboutUsService)
            : base(aboutUsService, mediator, httpContext, userManager)
        {
            _aboutUsService = aboutUsService;
        }


        // GET: CountryController
        public async Task<ActionResult> Index()
        {

            return View(await _aboutUsService.GetAllAsync());
        }


        // GET: CountryController/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: CountryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(AboutUsVM aboutUsVM)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _aboutUsService.AddAsync(aboutUsVM);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }


            return View(aboutUsVM);

        }

        // GET: CountryController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Country = await _aboutUsService.GetCountryAsync(id);
            if (Country == null)
            {
                return NotFound();

            }
            return View(Country);
        }

        // POST: CountryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, AboutUsVM aboutUsVM)
        {
            if (id != aboutUsVM.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _aboutUsService.UpdateAsync(aboutUsVM);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsExist(aboutUsVM.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(aboutUsVM);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _aboutUsService.DeleteAsync((int)id);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _aboutUsService.AnyAsync(id);
        }
    }
}
