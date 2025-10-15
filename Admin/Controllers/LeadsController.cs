using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Lead;
using Application.ViewModels.Partner;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Admin.Controllers
{

    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.ManageWarehouses))]
    public class LeadsController : LoggedControllerBase
    {
        private readonly ILeadService _LeadRepository;
        private readonly ICityService _cityService;
        private readonly ICountryService _countryService;
        private readonly IPartnerService _partnerService;


        public LeadsController(ILeadService LeadService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ICityService cityService, ICountryService countryService, IPartnerService partnerService)
            : base(LeadService, mediator, httpContext, userManager)
        {
            _LeadRepository = LeadService;
            _cityService = cityService;
            _countryService = countryService;
            _partnerService = partnerService;
        }


        [RequiredRoles(nameof(Roles.Admin))]
        public async Task<ActionResult> Index()
        {
            return View(await _LeadRepository.GetAllAsync());
        }


        [HttpGet]
        public async Task<ActionResult> GetCitiesByCountryId(int countryId, int? cityId)
        {
            ViewData["Cities"] = await _cityService.GetCitySelectListAsync(countryId, cityId);
            return PartialView("_Cities");
        }

        [RequiredRoles(nameof(Roles.Admin))]
        [HttpPost]
        public async Task<ActionResult> MoveToPartner(int id)
        {
            try
            {
                var result = await _partnerService.AddAsync(new PartnerVM()
                {
                    LeadId = id
                });
                return Json(result ? "Moved" : "Failed");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return Json("Failed");
        }


        [RequiredRoles(nameof(Roles.Admin))]
        public async Task<IActionResult> Create()
        {
            ViewData["Countries"] = await _countryService.GetCountrySelectListAsync();

            return View();
        }

        [RequiredRoles(nameof(Roles.Admin))]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(LeadVM Lead)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Lead.CreatedById = currentUserId;
                    Lead.UpdatedById = currentUserId;

                    var result = await _LeadRepository.AddAsync(Lead);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }

            ViewData["Countries"] = await _countryService.GetCountrySelectListAsync(Lead.CountryId);

            return View(Lead);

        }

        [RequiredRoles(nameof(Roles.Admin))]
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Lead = await _LeadRepository.GetLeadAsync(id);
            if (Lead == null)
            {
                return NotFound();

            }
            ViewData["Countries"] = await _countryService.GetCountrySelectListAsync(Lead.CountryId);

            return View(Lead);
        }

        [RequiredRoles(nameof(Roles.Admin))]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, LeadVM Lead)
        {
            if (id != Lead.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Lead.UpdatedById = currentUserId;
                    var result = await _LeadRepository.UpdateAsync(Lead);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsLeadExist(Lead.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["Countries"] = await _countryService.GetCountrySelectListAsync(Lead.CountryId);

            return View(Lead);
        }

        [RequiredRoles(nameof(Roles.Admin))]
        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _LeadRepository.DeleteAsync((int)id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsLeadExist(int id)
        {
            return await _LeadRepository.AnyAsync(id);
        }
    }
}