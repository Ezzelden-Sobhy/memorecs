using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Template;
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
    public class TemplatesController : LoggedControllerBase
    {
        private readonly ITemplateService _TemplateService;
        private readonly IMaterialCategoryService _materialCategoryService;
        private readonly IMaterialItemService _materialItemService;

        public TemplatesController(ITemplateService TemplateService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IMaterialCategoryService materialCategoryService, IMaterialItemService materialItemService)
            : base(TemplateService, mediator, httpContext, userManager)
        {
            _TemplateService = TemplateService;
            _materialCategoryService = materialCategoryService;
            _materialItemService = materialItemService;
            _TemplateService = TemplateService;
        }


        // GET: TemplatesController
        public async Task<ActionResult> Index()
        {
            return View(await _TemplateService.GetAllAsync());
        }


        [HttpGet]
        public async Task<ActionResult> GetMaterialItemsByMaterialCategoryId(int materialCategoryId, int? materialItemId)
        {
            ViewData["MaterialItems"] = await _materialItemService.GetMaterialItemSelectListAsync(materialCategoryId, materialItemId);
            return PartialView("_MaterialItems");
        }

        // GET: TemplatesController/Create
        public async Task<IActionResult> Create()
        {
            ViewData["MaterialCategories"] = await _materialCategoryService.GetProductCategorySelectListAsync();

            return View();
        }

        // POST: TemplatesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(TemplateVM Templates)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Templates.CreatedById = currentUserId;
                    Templates.UpdatedById = currentUserId;

                    var result = await _TemplateService.AddAsync(Templates);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }

            ViewData["MaterialCategories"] = await _materialCategoryService.GetProductCategorySelectListAsync(Templates.MaterialCategoryId);

            return View(Templates);

        }

        // GET: TemplatesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Templates = await _TemplateService.GetTemplateAsync(id);
            if (Templates == null)
            {
                return NotFound();

            }
            ViewData["MaterialCategories"] = await _materialCategoryService.GetProductCategorySelectListAsync(Templates.MaterialCategoryId);

            return View(Templates);
        }

        // POST: TemplatesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, TemplateVM Templates)
        {
            if (id != Templates.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Templates.UpdatedById = currentUserId;
                    var result = await _TemplateService.UpdateAsync(Templates);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsTemplatesExist(Templates.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["MaterialCategories"] = await _materialCategoryService.GetProductCategorySelectListAsync(Templates.MaterialCategoryId);

            return View(Templates);
        }


        public async Task<JsonResult> JsonDelete(int id)
        {
            if (id == 0)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _TemplateService.DeleteAsync(id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsTemplatesExist(int id)
        {
            return await _TemplateService.AnyAsync(id);
        }
    }
}