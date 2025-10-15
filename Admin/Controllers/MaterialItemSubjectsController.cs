using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Material.MaterialItemSubject;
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
    public class MaterialItemSubjectsController : LoggedControllerBase
    {
        private readonly IMaterialItemSubjectService _MaterialItemSubjectService;
        private readonly ILanguageService _languageService;
        private readonly IMaterialItemService _materialItemService;

        public MaterialItemSubjectsController(IMaterialItemSubjectService MaterialItemSubjectService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ILanguageService languageService, IMaterialItemService materialItemService)
            : base(MaterialItemSubjectService, mediator, httpContext, userManager)
        {
            _MaterialItemSubjectService = MaterialItemSubjectService;
            _languageService = languageService;
            _materialItemService = materialItemService;
            _MaterialItemSubjectService = MaterialItemSubjectService;
        }


        // GET: MaterialItemSubjectsController
        public async Task<ActionResult> Index(int materialItemId)
        {
            return View(await _MaterialItemSubjectService.GetAllAsync(materialItemId));
        }



        // GET: MaterialItemSubjectsController/Create
        public async Task<IActionResult> Create(int materialItemId)
        {
            ViewData["Languages"] = await _languageService.GetSelectList();
            var materialItem = await _materialItemService.GetMaterialItemAsync(materialItemId);
            return View(new MaterialItemSubjectVM()
            {
                MaterialItemId = materialItemId,
                Video = materialItem?.Video ?? false,
                Audio = materialItem?.Audio ?? false
            });
        }

        // POST: MaterialItemSubjectsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int materialItemId, MaterialItemSubjectVM MaterialItemSubjects)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    MaterialItemSubjects.CreatedById = currentUserId;
                    MaterialItemSubjects.UpdatedById = currentUserId;

                    var result = await _MaterialItemSubjectService.AddAsync(MaterialItemSubjects);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { materialItemId });
                    }
                }
                catch
                {
                }

            }
            ViewData["Languages"] = await _languageService.GetSelectList(MaterialItemSubjects.LanguageId);

            return View(MaterialItemSubjects);

        }

        // GET: MaterialItemSubjectsController/Edit/5
        public async Task<ActionResult> Edit(int materialItemId, int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var MaterialItemSubjects = await _MaterialItemSubjectService.GetMaterialItemSubjectAsync(id, materialItemId: materialItemId);
            if (MaterialItemSubjects == null)
            {
                return NotFound();

            }
            ViewData["Languages"] = await _languageService.GetSelectList(MaterialItemSubjects.LanguageId);
            var materialItem = await _materialItemService.GetMaterialItemAsync(materialItemId);
            MaterialItemSubjects.Video = materialItem?.Video ?? false;
            MaterialItemSubjects.Audio = materialItem?.Audio ?? false;
            return View(MaterialItemSubjects);
        }

        // POST: MaterialItemSubjectsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, int materialItemId, MaterialItemSubjectVM MaterialItemSubjects)
        {
            if (id != MaterialItemSubjects.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    MaterialItemSubjects.UpdatedById = currentUserId;
                    var result = await _MaterialItemSubjectService.UpdateAsync(MaterialItemSubjects);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { materialItemId });
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsMaterialItemSubjectsExist(MaterialItemSubjects.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["Languages"] = await _languageService.GetSelectList(MaterialItemSubjects.LanguageId);

            return View(MaterialItemSubjects);
        }


        public async Task<JsonResult> JsonDelete(int materialItemId, int id)
        {
            if (id == 0)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _MaterialItemSubjectService.DeleteAsync(id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsMaterialItemSubjectsExist(int id)
        {
            return await _MaterialItemSubjectService.AnyAsync(id);
        }
    }
}