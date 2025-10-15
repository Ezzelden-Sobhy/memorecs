using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels;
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
    public class ProductPricesController : LoggedControllerBase
    {
        private readonly IProductPriceService _ProductPriceRepository;


        public ProductPricesController(IProductPriceService productPriceService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(productPriceService, mediator, httpContext, userManager)
        {
            _ProductPriceRepository = productPriceService;
        }


        // GET: ProductPriceController
        public async Task<ActionResult> Index(int productId)
        {

            return View(await _ProductPriceRepository.GetAllAsync(productId));
        }


        // GET: ProductPriceController/Create
        public async Task<IActionResult> Create(int productId)
        {
            return View(new ProductPriceVM { ProductId = productId });
        }


        // POST: ProductPriceController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int productId, ProductPriceVM ProductPrice)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    ProductPrice.CreatedById = currentUserId;
                    ProductPrice.UpdatedById = currentUserId;

                    var result = await _ProductPriceRepository.AddAsync(ProductPrice);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { productId });
                    }
                }
                catch
                {
                }

            }


            return View(ProductPrice);

        }

        // GET: ProductPriceController/Edit/5
        public async Task<ActionResult> Edit(int id, int productId)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var ProductPrice = await _ProductPriceRepository.GetProductPriceAsync(id);
            if (ProductPrice == null)
            {
                return NotFound();

            }
            return View(ProductPrice);
        }

        // POST: ProductPriceController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, int productId, ProductPriceVM ProductPrice)
        {
            if (id != ProductPrice.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    ProductPrice.UpdatedById = currentUserId;
                    var result = await _ProductPriceRepository.UpdateAsync(ProductPrice);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { productId });
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsProductPriceExist(ProductPrice.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(ProductPrice);
        }


        public async Task<JsonResult> JsonDelete(int productId, int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _ProductPriceRepository.DeleteAsync((int)id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsProductPriceExist(int id)
        {
            return await _ProductPriceRepository.AnyAsync(id);
        }
    }
}
