using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Language;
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
    [RequiredRoles(nameof(Roles.Admin))]
    public class LanguagesController : LoggedControllerBase
    {
        private readonly ILanguageService _LanguageService;
        private readonly IMaterialCategoryService _materialCategoryService;

        public LanguagesController(ILanguageService LanguageService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IMaterialCategoryService materialCategoryService)
            : base(LanguageService, mediator, httpContext, userManager)
        {
            _LanguageService = LanguageService;
            _materialCategoryService = materialCategoryService;
            _LanguageService = LanguageService;
        }


        // GET: LanguagesController
        public async Task<ActionResult> Index()
        {
            return View(await _LanguageService.GetAllAsync());
        }



        // GET: LanguagesController/Create
        public async Task<IActionResult> Create()
        {
            ViewData["MaterialCategories"] = await _materialCategoryService.GetSubCategorySelectListAsync();

            return View();
        }

        // POST: LanguagesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(LanguageVM Languages)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Languages.CreatedById = currentUserId;
                    Languages.UpdatedById = currentUserId;

                    var result = await _LanguageService.AddAsync(Languages);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }


            return View(Languages);

        }

        // GET: LanguagesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Languages = await _LanguageService.GetLanguageAsync(id);
            if (Languages == null)
            {
                return NotFound();

            }

            return View(Languages);
        }

        // POST: LanguagesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, LanguageVM Languages)
        {
            if (id != Languages.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Languages.UpdatedById = currentUserId;
                    var result = await _LanguageService.UpdateAsync(Languages);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsLanguagesExist(Languages.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(Languages);
        }


        public async Task<JsonResult> JsonDelete(int id)
        {
            if (id == 0)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _LanguageService.DeleteAsync(id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsLanguagesExist(int id)
        {
            return await _LanguageService.AnyAsync(id);
        }
    }
}