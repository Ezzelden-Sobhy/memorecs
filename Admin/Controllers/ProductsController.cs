using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Product;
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
    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.ManageWarehouses))]
    public class ProductsController : LoggedControllerBase
    {
        private readonly IProductService _ProductRepository;
        private readonly ICategoryService _categoryService;
        private readonly ITemplateService _templateService;


        public ProductsController(IProductService ProductService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ICategoryService categoryService, ITemplateService templateService)
            : base(ProductService, mediator, httpContext, userManager)
        {
            _ProductRepository = ProductService;
            _categoryService = categoryService;
            _templateService = templateService;
        }



        // GET: WarehouseController


        public async Task<ActionResult> Index()
        {
            ViewBag.Categories = await _categoryService.GetCategorySelectListAsync();

            return View(new ProductDataTableVM());
        }


        [HttpPost]
        public async Task<IActionResult> LoadDatatable([FromBody] JqueryDataTablesParameters param, ProductFilter? filter = null)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));

                bool isSales = User.IsInRole(nameof(Roles.Sales));
                var results = new JqueryDataTablesPagedResults<ProductDataTableVM>();


                results = await _ProductRepository.GetDatatableAsync(param, null, filter);

                return new JsonResult(new JqueryDataTablesResult<ProductDataTableVM>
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




        // GET: ProductController/Create
        public async Task<IActionResult> Create()
        {
            ViewData["Categories"] = await _categoryService.GetCategorySelectListAsync();
            ViewData["Templates"] = await _templateService.GetSelectListAsync();
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ProductVM Product)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Product.CreatedById = currentUserId;
                    Product.UpdatedById = currentUserId;

                    var result = await _ProductRepository.AddAsync(Product);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }

            ViewData["Categories"] = await _categoryService.GetCategorySelectListAsync(Product.CategoryId);
            ViewData["Templates"] = await _templateService.GetSelectListAsync(Product.TemplateId);

            return View(Product);

        }

        // GET: ProductController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Product = await _ProductRepository.GetProductAsync(id);
            if (Product == null)
            {
                return NotFound();

            }
            ViewData["Categories"] = await _categoryService.GetCategorySelectListAsync(Product.CategoryId);
            ViewData["Templates"] = await _templateService.GetSelectListAsync(Product.TemplateId);

            return View(Product);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, ProductVM Product)
        {
            if (id != Product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Product.UpdatedById = currentUserId;
                    var result = await _ProductRepository.UpdateAsync(Product);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsProductExist(Product.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["Categories"] = await _categoryService.GetCategorySelectListAsync(Product.CategoryId);
            ViewData["Templates"] = await _templateService.GetSelectListAsync(Product.TemplateId);

            return View(Product);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _ProductRepository.DeleteAsync(id.Value, currentUserId);
            if (result)
            {
                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsProductExist(int id)
        {
            return await _ProductRepository.AnyAsync(id);
        }
    }
}