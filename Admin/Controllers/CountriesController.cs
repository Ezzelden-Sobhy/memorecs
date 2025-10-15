using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Country;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin))]
    public class CountriesController : LoggedControllerBase
    {
        private readonly ICountryService _CountryRepository;


        public CountriesController(ICountryService CountriesService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(CountriesService, mediator, httpContext, userManager)
        {
            _CountryRepository = CountriesService;
        }


        // GET: CountryController
        public async Task<ActionResult> Index()
        {

            return View(await _CountryRepository.GetAllAsync());
        }


        // GET: CountryController/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: CountryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CountryVM Country)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _CountryRepository.AddAsync(Country);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }


            return View(Country);

        }

        // GET: CountryController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Country = await _CountryRepository.GetCountryAsync(id);
            if (Country == null)
            {
                return NotFound();

            }
            return View(Country);
        }

        // POST: CountryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, CountryVM Country)
        {
            if (id != Country.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _CountryRepository.UpdateAsync(Country);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsCountryExist(Country.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(Country);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _CountryRepository.DeleteAsync((int)id);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsCountryExist(int id)
        {
            return await _CountryRepository.AnyAsync(id);
        }
    }
}
