using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Material;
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
    public class MaterialCategoriesController : LoggedControllerBase
    {
        private readonly IMaterialCategoryService _MaterialCategoryService;

        public MaterialCategoriesController(IMaterialCategoryService MaterialCategoryService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(MaterialCategoryService, mediator, httpContext, userManager)
        {
            _MaterialCategoryService = MaterialCategoryService;
            _MaterialCategoryService = MaterialCategoryService;
        }


        // GET: CategoriesController
        public async Task<ActionResult> Index()
        {
            return View(await _MaterialCategoryService.GetAllAsync());
        }



        // GET: CategoriesController/Create
        public async Task<IActionResult> Create()
        {
            ViewData["ParentMaterialCategories"] = await _MaterialCategoryService.GetParentCategoriesSelectList();

            return View();
        }

        // POST: CategoriesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(MaterialCategoryVM Categories)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Categories.CreatedById = currentUserId;
                    Categories.UpdatedById = currentUserId;

                    var result = await _MaterialCategoryService.AddAsync(Categories);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }
            ViewData["ParentMaterialCategories"] = await _MaterialCategoryService.GetParentCategoriesSelectList(selectedId: Categories.ParentMaterialCategoryId);


            return View(Categories);

        }

        // GET: CategoriesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Categories = await _MaterialCategoryService.GetMaterialCategoryAsync(id);
            if (Categories == null)
            {
                return NotFound();

            }
            ViewData["ParentMaterialCategories"] = await _MaterialCategoryService.GetParentCategoriesSelectList(Categories.Id, Categories.ParentMaterialCategoryId);

            return View(Categories);
        }

        // POST: CategoriesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, MaterialCategoryVM Categories)
        {
            if (id != Categories.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Categories.UpdatedById = currentUserId;
                    var result = await _MaterialCategoryService.UpdateAsync(Categories);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsCategoriesExist(Categories.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["ParentMaterialCategories"] = await _MaterialCategoryService.GetParentCategoriesSelectList(Categories.Id, Categories.ParentMaterialCategoryId);

            return View(Categories);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _MaterialCategoryService.DeleteAsync((int)id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsCategoriesExist(int id)
        {
            return await _MaterialCategoryService.AnyAsync(id);
        }
    }
}