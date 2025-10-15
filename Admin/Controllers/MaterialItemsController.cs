using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Material.MaterialItem;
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
    public class MaterialItemsController : LoggedControllerBase
    {
        private readonly IMaterialItemService _MaterialItemService;
        private readonly IMaterialCategoryService _materialCategoryService;

        public MaterialItemsController(IMaterialItemService MaterialItemService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IMaterialCategoryService materialCategoryService)
            : base(MaterialItemService, mediator, httpContext, userManager)
        {
            _MaterialItemService = MaterialItemService;
            _materialCategoryService = materialCategoryService;
            _MaterialItemService = MaterialItemService;
        }


        // GET: materialItemsController
        public async Task<ActionResult> Index()
        {
            return View(await _MaterialItemService.GetAllAsync());
        }



        // GET: materialItemsController/Create
        public async Task<IActionResult> Create()
        {
            ViewData["MaterialCategories"] = await _materialCategoryService.GetSubCategorySelectListAsync();

            return View();
        }

        // POST: materialItemsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MaterialItemVM materialItems)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    materialItems.CreatedById = currentUserId;
                    materialItems.UpdatedById = currentUserId;

                    var result = await _MaterialItemService.AddAsync(materialItems);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }

            ViewData["MaterialCategories"] = await _materialCategoryService.GetSubCategorySelectListAsync(materialItems.MaterialCategoryId);

            return View(materialItems);

        }

        // GET: materialItemsController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var materialItems = await _MaterialItemService.GetMaterialItemAsync(id);
            if (materialItems == null)
            {
                return NotFound();

            }
            ViewData["MaterialCategories"] = await _materialCategoryService.GetSubCategorySelectListAsync(materialItems.MaterialCategoryId);

            return View(materialItems);
        }

        // POST: materialItemsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MaterialItemVM materialItems)
        {
            if (id != materialItems.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    materialItems.UpdatedById = currentUserId;
                    var result = await _MaterialItemService.UpdateAsync(materialItems);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsmaterialItemsExist(materialItems.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["MaterialCategories"] = await _materialCategoryService.GetSubCategorySelectListAsync(materialItems.MaterialCategoryId);

            return View(materialItems);
        }


        public async Task<JsonResult> JsonDelete(int id)
        {
            if (id == 0)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _MaterialItemService.DeleteAsync(id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsmaterialItemsExist(int id)
        {
            return await _MaterialItemService.AnyAsync(id);
        }
    }
}