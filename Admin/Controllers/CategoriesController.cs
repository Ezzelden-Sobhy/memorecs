using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Category;
using Application.ViewModels.Invoices;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Security.Claims;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin))]
    public class CategoriesController : LoggedControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(categoryService, mediator, httpContext, userManager)
        {
            _categoryService = categoryService;
        }


        // GET: CategoriesController
        public async Task<ActionResult> Index()
        {
            return View(new CategoryDatatableVM());
        }


        [HttpPost]
        public async Task<IActionResult> LoadDatatable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));

                bool isSales = User.IsInRole(nameof(Roles.Sales));
                var results = new JqueryDataTablesPagedResults<CategoryDatatableVM>();
            

                    results = await _categoryService.GetDatatableAsync(param);
                
                return new JsonResult(new JqueryDataTablesResult<CategoryDatatableVM>
                {
                    Draw = param.Draw,
                    Data = results.Items,
                    RecordsFiltered = results.TotalSize,
                    RecordsTotal = results.TotalSize
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }

        // GET: CategoriesController/Create
        public async Task<IActionResult> Create()
        {

            return View();
        }

        // POST: CategoriesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CategoryVM Categories)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Categories.CreatedById = currentUserId;
                    Categories.UpdatedById = currentUserId;

                    var result = await _categoryService.AddAsync(Categories);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }


            return View(Categories);

        }

        // GET: CategoriesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Categories = await _categoryService.GetCategoryAsync(id);
            if (Categories == null)
            {
                return NotFound();

            }

            return View(Categories);
        }

        // POST: CategoriesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, CategoryVM Categories)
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
                    var result = await _categoryService.UpdateAsync(Categories);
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

            return View(Categories);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _categoryService.DeleteAsync((int)id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsCategoriesExist(int id)
        {
            return await _categoryService.AnyAsync(id);
        }
    }
}