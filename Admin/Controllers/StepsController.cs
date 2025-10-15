using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Step;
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
    public class StepsController : LoggedControllerBase
    {
        private readonly IStepService _stepService;


        public StepsController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IStepService stepService)
            : base(stepService, mediator, httpContext, userManager)
        {
            _stepService = stepService;
        }


        // GET: CountryController
        public async Task<ActionResult> Index()
        {

            return View(await _stepService.GetAllAsync());
        }


        // GET: CountryController/Create
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // POST: CountryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(StepVM stepVM)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _stepService.AddAsync(stepVM);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }


            return View(stepVM);

        }

        // GET: CountryController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Country = await _stepService.GetAsync(id);
            if (Country == null)
            {
                return NotFound();

            }
            return View(Country);
        }

        // POST: CountryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, StepVM stepVM)
        {
            if (id != stepVM.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _stepService.UpdateAsync(stepVM);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsExist(stepVM.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(stepVM);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var result = await _stepService.DeleteAsync((int)id);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsExist(int id)
        {
            return await _stepService.AnyAsync(id);
        }
    }
}
