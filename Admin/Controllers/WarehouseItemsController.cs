using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Warehouse.WarehouseItem;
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
    public class WarehouseItemsController : LoggedControllerBase
    {
        private readonly IWarehouseItemService _warehouseItemRepository;
        private readonly IProductService _productService;


        public WarehouseItemsController(IWarehouseItemService warehouseItemRepository, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IProductService productService)
            : base(warehouseItemRepository, mediator, httpContext, userManager)
        {
            _warehouseItemRepository = warehouseItemRepository;
            _productService = productService;
        }


        // GET: WarehouseItemController
        public async Task<ActionResult> Index(int WarehouseId)
        {

            return View(await _warehouseItemRepository.GetAllAsync(WarehouseId));
        }


        // GET: WarehouseItemController/Create
        public async Task<IActionResult> Create(int WarehouseId)
        {
            ViewData["Products"] = await _productService.GetProductSelectListAsync(WarehouseId);
            return View(new WarehouseItemVM { WarehouseId = WarehouseId });
        }


        // POST: WarehouseItemController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int WarehouseId, WarehouseItemVM warehouseItem)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    warehouseItem.CreatedById = currentUserId;
                    warehouseItem.UpdatedById = currentUserId;

                    var result = await _warehouseItemRepository.AddAsync(warehouseItem);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { WarehouseId });
                    }
                }
                catch
                {
                }

            }
            ViewData["Products"] = await _productService.GetProductSelectListAsync(WarehouseId, warehouseItem.ProductId);


            return View(warehouseItem);

        }

        // GET: WarehouseItemController/Edit/5
        public async Task<ActionResult> Edit(int id, int WarehouseId)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var WarehouseItem = await _warehouseItemRepository.GetWarehouseItemAsync(id);
            if (WarehouseItem == null)
            {
                return NotFound();

            }
            ViewData["Products"] = await _productService.GetProductSelectListAsync(WarehouseId, WarehouseItem.ProductId);

            return View(WarehouseItem);
        }

        // POST: WarehouseItemController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, int WarehouseId, WarehouseItemVM warehouseItem)
        {
            if (id != warehouseItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    warehouseItem.UpdatedById = currentUserId;
                    var result = await _warehouseItemRepository.UpdateAsync(warehouseItem);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { WarehouseId });
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsWarehouseItemExist(warehouseItem.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewData["Products"] = await _productService.GetProductSelectListAsync(WarehouseId, warehouseItem.ProductId);

            return View(warehouseItem);
        }


        public async Task<JsonResult> JsonDelete(int WarehouseId, int? id)
        {
            if (id == null)
            {
                return Json("Failed");
            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _warehouseItemRepository.DeleteAsync((int)id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsWarehouseItemExist(int id)
        {
            return await _warehouseItemRepository.AnyAsync(id);
        }
    }
}
