using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Group;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Application.ViewModels.Product;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin))]
    public class ProductSettingsController : LoggedControllerBase
    {
        private readonly IProductSettingService _productSettingRepository;


        public ProductSettingsController(IProductSettingService productSettingRepository, IMediator mediator,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(productSettingRepository, mediator, httpContext, userManager)
        {
            _productSettingRepository = productSettingRepository;
        }


        // GET: ProductSettingController/Edit/5
        public async Task<ActionResult> Edit(int productId)
        {
            if (productId == 0)
            {
                return NotFound();
            }

            var ProductSetting = await _productSettingRepository.GetProductSettingVmAsync(productId);

            return View(ProductSetting);
        }

        // POST: ProductSettingController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int? id, int productId, ProductSettingVM ProductSetting)
        {
            if (productId != ProductSetting.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    ProductSetting.UpdatedById = currentUserId;
                    var result = await _productSettingRepository.UpdateAsync(ProductSetting);
                    if (result)
                    {
                        return RedirectToAction(nameof(Edit), new { productId });
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                }
            }

            return View(ProductSetting);
        }


        [HttpPost]
        public async Task<ActionResult> ApplyQrCodeSettings(int productId, CancellationToken ct = default)
        {
            if (productId <= 0)
            {
                return NotFound();
            }

            try
            {
                var result = await _productSettingRepository.ApplyQrSettingsAsync(productId, ct);
                if (result)
                {
                    return Ok(new { status = "success" });
                }
            }
            catch (DbUpdateConcurrencyException)
            {
            }

            return Ok(new { status = "error" });
        }
    }
}