using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.HomePage;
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
    public class BannersController : LoggedControllerBase
    {
        private readonly IHomeBannerService _homeBannerService;


        public BannersController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IHomeBannerService homeBannerService)
            : base(homeBannerService, mediator, httpContext, userManager)
        {
            _homeBannerService = homeBannerService;
        }


        // GET: CountryController
        public async Task<ActionResult> Index()
        {

            var banner = await _homeBannerService.GetAllAsync();
            if (banner.Any())
            {

                return RedirectToAction("Edit", new { id = banner.Select(e => e.Id).FirstOrDefault() });
            }

            return RedirectToAction("Create");


            //return View(await _homeBannerService.GetAllAsync());

        }





        // GET: CountryController/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: CountryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(BannerVM bannerVM)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _homeBannerService.AddAsync(bannerVM);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }


            return View(bannerVM);

        }

        // GET: CountryController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Country = await _homeBannerService.GetAsync(id);
            if (Country == null)
            {
                return NotFound();

            }
            return View(Country);
        }

        // POST: CountryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, BannerVM bannerVM)
        {
            if (id != bannerVM.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _homeBannerService.UpdateAsync(bannerVM);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsCountryExist(bannerVM.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(bannerVM);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _homeBannerService.DeleteAsync((int)id);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsCountryExist(int id)
        {
            return await _homeBannerService.AnyAsync(id);
        }
    }
}
