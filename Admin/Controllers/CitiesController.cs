using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.City;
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
    public class CitiesController : LoggedControllerBase
    {
        private readonly ICityService _cityRepository;


        public CitiesController(ICityService citiesService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(citiesService, mediator, httpContext, userManager)
        {
            _cityRepository = citiesService;
        }


        // GET: CityController
        public async Task<ActionResult> Index(int countryId)
        {

            return View(await _cityRepository.GetAllAsync(countryId));
        }


        // GET: CityController/Create
        public async Task<IActionResult> Create(int countryId)
        {
            return View(new CityVM { CountryId = countryId });
        }


        // POST: CityController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int countryId, CityVM City)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _cityRepository.AddAsync(City);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { countryId });
                    }
                }
                catch
                {
                }

            }


            return View(City);

        }

        // GET: CityController/Edit/5
        public async Task<ActionResult> Edit(int id, int countryId)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var City = await _cityRepository.GetCityAsync(id);
            if (City == null)
            {
                return NotFound();

            }
            return View(City);
        }

        // POST: CityController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, int countryId, CityVM City)
        {
            if (id != City.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _cityRepository.UpdateAsync(City);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { countryId });
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsCityExist(City.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(City);
        }


        public async Task<JsonResult> JsonDelete(int countryId, int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _cityRepository.DeleteAsync((int)id);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsCityExist(int id)
        {
            return await _cityRepository.AnyAsync(id);
        }
    }
}
