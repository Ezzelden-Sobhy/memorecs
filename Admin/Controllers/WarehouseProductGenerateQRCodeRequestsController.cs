using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Warehouse;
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
    public class WarehouseProductGenerateQRCodeRequestsController : LoggedControllerBase
    {
        private readonly IWarehouseProductGenerateQRCodeRequestService _warehouseProductGenerateQrCodeRequestRepository;
        private readonly IRecordService _recordService;
        private readonly IWarehouseItemService _warehouseItemService;
        private readonly IManageStockService _manageStockService;


        public WarehouseProductGenerateQRCodeRequestsController(IWarehouseProductGenerateQRCodeRequestService warehouseProductGenerateQrCodeRequestRepository, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IRecordService recordService, IManageStockService manageStockService,  IWarehouseItemService warehouseItemService)
            : base(warehouseProductGenerateQrCodeRequestRepository, mediator, httpContext, userManager)
        {
            _warehouseProductGenerateQrCodeRequestRepository = warehouseProductGenerateQrCodeRequestRepository;
            _recordService = recordService;
            _manageStockService = manageStockService;
            _warehouseItemService = warehouseItemService;
        }


        // GET: WarehouseProductGenerateQRCodeRequestController
        public async Task<ActionResult> Index(int WarehouseId, int WarehouseItemId)
        {

            return View(await _warehouseProductGenerateQrCodeRequestRepository.GetAllAsync(WarehouseId, WarehouseItemId));
        }


        // GET: WarehouseProductGenerateQRCodeRequestController/Create
        public async Task<IActionResult> Create(int WarehouseId, int WarehouseItemId)
        {
            var selectedProduct = await _warehouseItemService.GetWarehouseItemAsync(WarehouseItemId);
            return View(new WarehouseProductGenerateQRCodeRequestVM { WarehouseId = WarehouseId, WarehouseItemId = WarehouseItemId , TimeLimit = selectedProduct?.TimeLimit ?? 0});
        }


        // POST: WarehouseProductGenerateQRCodeRequestController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int WarehouseId, int WarehouseItemId, WarehouseProductGenerateQRCodeRequestVM warehouseProductGenerateQrCodeRequest)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var selectedProduct = await _warehouseItemService.GetWarehouseItemAsync(WarehouseItemId);

                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    warehouseProductGenerateQrCodeRequest.CreatedById = currentUserId;
                    warehouseProductGenerateQrCodeRequest.UpdatedById = currentUserId;
                    warehouseProductGenerateQrCodeRequest.TimeLimit = selectedProduct?.TimeLimit ?? 0;

                    var result = await _warehouseProductGenerateQrCodeRequestRepository.AddAsync(warehouseProductGenerateQrCodeRequest);
                    if (result.Item1)
                    {
                        await _manageStockService.UpdateQrCodeWarehouseItemByStatus(warehouseProductGenerateQrCodeRequest.RequestStatus, result.Item2);
                        return RedirectToAction(nameof(Index), new { WarehouseId, WarehouseItemId });
                    }
                }
                catch
                {
                }

            }


            return View(warehouseProductGenerateQrCodeRequest);

        }

        // GET: WarehouseProductGenerateQRCodeRequestController/Edit/5
        public async Task<ActionResult> Edit(int id, int WarehouseId, int WarehouseItemId)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var WarehouseProductGenerateQRCodeRequest = await _warehouseProductGenerateQrCodeRequestRepository.GetWarehouseProductGenerateQRCodeRequestAsync(id);
            if (WarehouseProductGenerateQRCodeRequest == null)
            {
                return NotFound();

            }

            return View(WarehouseProductGenerateQRCodeRequest);
        }

        // POST: WarehouseProductGenerateQRCodeRequestController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, int WarehouseId, int WarehouseItemId, WarehouseProductGenerateQRCodeRequestVM warehouseProductGenerateQrCodeRequest)
        {
            if (id != warehouseProductGenerateQrCodeRequest.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var selectedProduct = await _warehouseItemService.GetWarehouseItemAsync(WarehouseItemId);

                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    warehouseProductGenerateQrCodeRequest.UpdatedById = currentUserId;
                    warehouseProductGenerateQrCodeRequest.TimeLimit = selectedProduct?.TimeLimit ?? 0;
                    var result = await _warehouseProductGenerateQrCodeRequestRepository.UpdateAsync(warehouseProductGenerateQrCodeRequest);
                    if (result.Item1)
                    {
                        await _manageStockService.UpdateQrCodeWarehouseItemByStatus(warehouseProductGenerateQrCodeRequest.RequestStatus, result.Item2);

                        return RedirectToAction(nameof(Index), new { WarehouseId, WarehouseItemId });
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsWarehouseProductGenerateQRCodeRequestExist(warehouseProductGenerateQrCodeRequest.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }


            return View(warehouseProductGenerateQrCodeRequest);
        }


        public async Task<JsonResult> JsonDelete(int WarehouseId, int WarehouseItemId, int? id)
        {
            if (id == null)
            {
                return Json("Failed");
            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _warehouseProductGenerateQrCodeRequestRepository.DeleteAsync((int)id, currentUserId);
            if (result.Item1)
            {
                await _manageStockService.UpdateQrCodeWarehouseItemByStatus(RequestStatus.Canceled, result.Item2);
                return Json("Removed");
            }
            return Json("Failed");
        }


        public async Task<JsonResult> JsonCancel(int WarehouseId, int WarehouseItemId, int id)
        {
            if (id == null)
            {
                return Json("Failed");
            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _warehouseProductGenerateQrCodeRequestRepository.CancelAsync(id, currentUserId);
            if (result.Item1)
            {
                await _manageStockService.UpdateQrCodeWarehouseItemByStatus(RequestStatus.Canceled, result.Item2);

                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<JsonResult> JsonApprove(int WarehouseId, int WarehouseItemId, int id)
        {
            if (id == null)
            {
                return Json("Failed");
            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _warehouseProductGenerateQrCodeRequestRepository.ApproveAsync(id, currentUserId);
            if (result.Item1)
            {
                await _manageStockService.UpdateQrCodeWarehouseItemByStatus(RequestStatus.Approved, result.Item2);

                var generateQrResult = await _recordService.AddBulkAsync(id);
                if (generateQrResult)
                {
                    return Json("Removed");
                }

            }
            return Json("Failed");
        }

        public async Task<bool> IsWarehouseProductGenerateQRCodeRequestExist(int id)
        {
            return await _warehouseProductGenerateQrCodeRequestRepository.AnyAsync(id);
        }
    }
}