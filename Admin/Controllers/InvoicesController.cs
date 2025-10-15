using Admin.Controllers.Base;
using Application.Service.Helpers;
using Application.Service.Interface;
using Application.ViewModels.Invoices;
using Application.ViewModels.Record;
using Application.ViewModels.Warehouse.WarehouseItem;
using Data.Service;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Security.Claims;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.ManageInvoices), nameof(Roles.Sales))]
    public class InvoicesController : LoggedControllerBase
    {
        private readonly IInvoiceService _InvoiceRepository;
        private readonly IPartnerService _partnerService;
        private readonly IWarehouseService _warehouseService;
        private readonly IWarehouseItemService _warehouseItemService;
        private readonly IProductPriceService _productPriceService;
        private readonly IInvoiceItemService _invoiceItemService;
        private readonly IManageStockService _manageStockService;
        private readonly UserManager<ApplicationUser> _userManager;

        public InvoicesController(IInvoiceService CountriesService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IWarehouseItemService warehouseItemService, IWarehouseService warehouseService, IPartnerService partnerService, IProductPriceService productPriceService, IInvoiceItemService invoiceItemService, IManageStockService manageStockService)
            : base(CountriesService, mediator, httpContext, userManager)
        {
            _InvoiceRepository = CountriesService;
            _warehouseItemService = warehouseItemService;
            _warehouseService = warehouseService;
            _partnerService = partnerService;
            _productPriceService = productPriceService;
            _invoiceItemService = invoiceItemService;
            _manageStockService = manageStockService;
            _userManager = userManager;
        }


        // GET: InvoiceController
        public async Task<ActionResult> Index()
        {
            ViewBag.Warehouses = await _warehouseService.GetMultiSelectList();
            return View(new InvoiceDatatableVM());
        }


        [HttpPost]
        public async Task<IActionResult> LoadDatatable([FromBody] JqueryDataTablesParameters param, InvoicesFilter filter)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));

                bool isSales = User.IsInRole(nameof(Roles.Sales));
                var results = new JqueryDataTablesPagedResults<InvoiceDatatableVM>();
                if (isSales)
                {
                    var userId = _userManager.GetUserId(User);
                    results = await _InvoiceRepository.GetDatatableAsync(param, filter, userId);

                }
                else
                {

                    results = await _InvoiceRepository.GetDatatableAsync(param, filter);
                }

                return new JsonResult(new JqueryDataTablesResult<InvoiceDatatableVM>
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


        // GET: InvoiceController/Create
        public async Task<IActionResult> Create()
        {
            ViewData["Partners"] = await _partnerService.GetSelectListAsync("en");
            ViewData["Warehouses"] = await _warehouseService.GetSelectListAsync("en");
            //TODO: get the reference invoices for the selected Warehouse
            return View();
        }


        // GET: InvoiceController/Create
        public async Task<IActionResult> GetReferenceInvoices(int WarehouseId, InvoicePayType invoicePayType, int? invoiceId = null, int? partnerId = null, int? selectedId = null)
        {
            IEnumerable<SelectListItem> result = null;
            bool isSales = User.IsInRole(nameof(Roles.Sales));
            if (isSales)
            {
                var userId = _userManager.GetUserId(User);

                result = await _InvoiceRepository.GetReferenceInvoicesSelectListAsync(invoicePayType, currentInvoiceId: invoiceId, partnerId: partnerId, selectedId: selectedId, WarehouseId, userId);
            }
            else
            {
                result = await _InvoiceRepository.GetReferenceInvoicesSelectListAsync(invoicePayType, currentInvoiceId: invoiceId, partnerId: partnerId, selectedId: selectedId, WarehouseId);

            }
            ViewData["ReferenceInvoices"] = result;
            return PartialView("_ReferenceInvoices");
        }

        // POST: InvoiceController/Create
        [HttpPost]
        public async Task<ActionResult> PublishInvoice(int invoiceId)
        {
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _InvoiceRepository.PublishInvoice(invoiceId, currentUserId);
            if (result.Succeeded)
            {

                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(ManageInvoice), new { id = invoiceId });
        }

        [HttpPost]
        public async Task<IActionResult> Canceled(int invoiceId)
        {
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _InvoiceRepository.CancelInvoice(invoiceId, currentUserId);
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(ManageInvoice), new { id = invoiceId });
        }


        [RequiredRoles(nameof(Roles.Admin), nameof(Roles.ManageInvoices))]
        [HttpPost]
        public async Task<IActionResult> ConfirmInvoice(ConfirmInvoiceVM model)
        {
            if (ModelState.IsValid)
            {
                var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                var result = await _InvoiceRepository.ConfirmInvoice(model, currentUserId);
                if (!result.Succeeded)
                    return Json(new { succeeded = false, msg = result.Error });

                return Json(new { succeeded = true });
            }
            return Json(new { succeeded = false, msg = "Failed to confirm invoice, Please check the invoice details and try again" });

        }


        // POST: InvoiceController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(InvoiceVM Invoice, string? saveAndContinue = null)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Invoice.CreatedById = currentUserId;
                    Invoice.UpdatedById = currentUserId;
                    if (!string.IsNullOrWhiteSpace(saveAndContinue))
                    {
                        Invoice.InvoiceStep = InvoiceStep.Submitted;
                    }

                    var result = await _InvoiceRepository.AddAsync(Invoice);
                    if (result.Item1)
                    {

                        if (Invoice.InvoiceStep == InvoiceStep.Submitted)
                        {
                            return RedirectToAction(nameof(ManageInvoice), new { id = result.Item2 });

                        }

                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }

            ViewData["Partners"] = await _partnerService.GetSelectListAsync("en", Invoice.PartnerId);
            ViewData["Warehouses"] = await _warehouseService.GetSelectListAsync("en", Invoice.WarehouseId);


            ViewData["ReferenceInvoices"] = await _InvoiceRepository.GetReferenceInvoicesSelectListAsync(
                Invoice.InvoicePayType,
                Invoice.ReferenceInvoiceId,
                partnerId: Invoice.PartnerId,
                selectedId: Invoice.ReferenceInvoiceId,
                Invoice.WarehouseId);

            return View(Invoice);

        }

        // GET: InvoiceController/Edit/5
        public async Task<ActionResult> ManageInvoice(int id)
        {
            if (id == 0)
                return NotFound();

            var Invoice = await _InvoiceRepository.GetInvoiceAsync(id);
            if (Invoice == null)
                return NotFound();

            bool isSales = User.IsInRole(nameof(Roles.Sales));

            if (isSales && Invoice.InvoiceStep == InvoiceStep.Published)
                return RedirectToAction(nameof(Index));

            ViewData["HasChild"] = await _InvoiceRepository.InvoiceHasChildAsync(id); // if true block the invoice from paying , so that we can pay in the child invoice only
            ViewData["ModifiedQuantities"] = Invoice.InvoiceStep == InvoiceStep.Published && !string.IsNullOrWhiteSpace(Invoice.ItemsExcelModifications) ? await GetFile(Invoice.ItemsExcelModifications) : null;
            return View(Invoice);
        }

        private async static Task<List<List<string>>> GetFile(string fileName)
        {

            // Get the path to the Excel file within wwwroot
            var fileStream = await HelperMethods.GetObject(fileName, Config.AWSBucketAssets);

            if (fileStream == null)
                return null;

            IWorkbook workbook = new XSSFWorkbook(fileStream);
            ISheet sheet = workbook.GetSheetAt(0); // Assuming there's only one sheet

            // Read data from Excel and pass it to ViewData
            var excelData = new List<List<string>>();

            for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
            {
                var row = sheet.GetRow(rowIndex);

                if (row != null)
                {
                    var rowData = new List<string>();

                    for (int cellIndex = 0; cellIndex < row.LastCellNum; cellIndex++)
                    {
                        var cell = row.GetCell(cellIndex);

                        rowData.Add(cell?.ToString());
                    }

                    excelData.Add(rowData);
                }
            }
            return excelData;

        }

        [HttpPost]
        public async Task<IActionResult> GetInvoiceItems([FromBody] JqueryDataTablesParameters param, int id)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _invoiceItemService.GetWarehouseItemsListDataTableAsync(param, id);

                return new JsonResult(new JqueryDataTablesResult<InvoiceItemDatatableVM>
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


        [HttpPost]
        public async Task<IActionResult> GetWarehouseItems([FromBody] JqueryDataTablesParameters param, int id)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _warehouseItemService.GetWarehouseItemsListDataTableAsync(param, id);

                return new JsonResult(new JqueryDataTablesResult<WarehouseItemDatatable>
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


        [HttpGet]
        public async Task<IActionResult> GetWarehouseItemInfo(int id, int productId)
        {
            var results = await _warehouseItemService.GetWarehouseItemAsync(productId);
            if (results == null)
            {
                return PartialView("_ItemInfo");
            }
            var productPrices = await _productPriceService.GetProductPriceVmAsync(results.ProductId, "en");

            ViewData["ProductPrices"] = new SelectList(productPrices?.Select(e => new { Id = e.Id, Name = $"{e.Name} - {e.Price}" }), "Id", "Name");
            var invoiceItem = new InvoiceItemVM
            {
                ProductName = results.ProductName,
                WarehouseItemId = results.Id,
                Available = results.Available,
                InvoiceId = id

            };
            return PartialView("_ItemInfo", invoiceItem);
        }


        [HttpPost]
        public async Task<IActionResult> AddInvoiceItem(InvoiceItemVM model)
        {
            if (ModelState.IsValid)
            {
                //reserve the quantity i selected for this item from Warehouse & item & product
                var allowedItem = await _manageStockService.AllowedItem(model.WarehouseItemId, model.Quantity);
                if (allowedItem)
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    model.CreatedById = currentUserId;
                    model.UpdatedById = currentUserId;
                    var results = await _invoiceItemService.AddAsync(model);
                    if (results)
                    {
                        await _manageStockService.UpdateReservedWarehouseItemByStatus(RequestStatus.Approved, model.WarehouseItemId, model.Quantity);
                        return Json(new { succeeded = true, msg = "Item added to invoice" });
                    }
                }
            }

            return Json(new { succeeded = false, msg = "Failed to add item to invoice" });
        }




        [HttpPost]
        public async Task<IActionResult> RemoveInvoiceItem(int id)
        {
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            //reserve the quantity i selected for this item from Warehouse & item & product
            if (currentUserId != null)
            {
                var results = await _invoiceItemService.RemoveAsync(id, currentUserId);
                if (results.Item1)
                {
                    await _manageStockService.UpdateReservedWarehouseItemByStatus(RequestStatus.Canceled, results.Item2, results.Item3);
                    return Json("Removed");
                }
            }

            return Json("Failed");
        }


        [HttpGet]
        public async Task<IActionResult> GetInvoiceItemModal(int id)
        {
            var invoiceItem = await _invoiceItemService.GetInvoiceItemAsync(id, true);
            if (invoiceItem == null)
            {
                return PartialView("_ItemPartialyDamagedAndAccepted");
            }
            return PartialView("_ItemPartialyDamagedAndAccepted", new PrepareInvoiceItemAcceptAndDamageVM()
            {
                Available = invoiceItem.Available,
                Damaged = invoiceItem.Damaged,
                Accepted = invoiceItem.Accepted,
                InvoiceId = invoiceItem.Id,
                Id = invoiceItem.Id,
                WarehouseItemId = invoiceItem.WarehouseItemId,
                ProductName = invoiceItem.ProductName,
                InvoiceStatus = invoiceItem.InvoiceStatus,

            });
        }


        [HttpPost]
        public async Task<IActionResult> UpdateInvoiceItem(PrepareInvoiceItemAcceptAndDamageVM model)
        {
            if (ModelState.IsValid)
            {
                var invoiceItem = await _invoiceItemService.GetInvoiceItemAsync(model.Id, true);

                var itemAcceptedAndDamaged = (model.Accepted ?? 0) + (model.Damaged ?? 0);
                if (invoiceItem == null || itemAcceptedAndDamaged > invoiceItem.Available)
                {
                    return Json(new { status = "Failed", msg = "Update failed, Please check the item details and try again" });
                }
                //reserve the quantity i selected for this item from Warehouse & item & product
                var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                invoiceItem.UpdatedById = currentUserId;
                invoiceItem.Accepted = (model.Accepted ?? 0);
                invoiceItem.Available = (model.Accepted ?? 0);
                invoiceItem.Damaged = (model.Damaged ?? 0);
                if (await _invoiceItemService.UpdateAcceptedAndDamaged(model))
                {
                    return Json(new { status = "Success", msg = "Item updated successfully" });
                }
            }

            return Json(new { status = "Failed", msg = "Failed to add item to invoice" });
        }


        // GET: InvoiceController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Invoice = await _InvoiceRepository.GetInvoiceAsync(id);
            if (Invoice == null)
            {
                return NotFound();

            }
            ViewData["Partners"] = await _partnerService.GetSelectListAsync("en", Invoice.PartnerId);
            ViewData["Warehouses"] = await _warehouseService.GetSelectListAsync("en", Invoice.WarehouseId);

            ViewData["ReferenceInvoices"] = await _InvoiceRepository.GetReferenceInvoicesSelectListAsync(invoicePayType: Invoice.InvoicePayType,
                currentInvoiceId: Invoice.Id,
                partnerId: Invoice.PartnerId,
                selectedId: Invoice.ReferenceInvoiceId,
                WarehouseId: Invoice.WarehouseId);

            return View(Invoice);
        }

        // POST: InvoiceController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, InvoiceVM Invoice, string? saveAndContinue = null)
        {
            if (id != Invoice.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Invoice.UpdatedById = currentUserId;
                    if (!string.IsNullOrWhiteSpace(saveAndContinue))
                    {
                        Invoice.InvoiceStep = InvoiceStep.Submitted;
                    }
                    var result = await _InvoiceRepository.UpdateAsync(Invoice);
                    if (result.Item1)
                    {
                        if (Invoice.InvoiceStep == InvoiceStep.Submitted)
                        {
                            return RedirectToAction(nameof(ManageInvoice), new { id = result.Item2 });

                        }
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsInvoiceExist(Invoice.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["Partners"] = await _partnerService.GetSelectListAsync("en", Invoice.PartnerId);
            ViewData["Warehouses"] = await _warehouseService.GetSelectListAsync("en", Invoice.WarehouseId);
            ViewData["ReferenceInvoices"] = await _InvoiceRepository.GetReferenceInvoicesSelectListAsync(
                Invoice.InvoicePayType,
                currentInvoiceId: Invoice.Id,
                partnerId: Invoice.PartnerId,
                selectedId: Invoice.ReferenceInvoiceId,
                WarehouseId: Invoice.WarehouseId);

            return View(Invoice);
        }


        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }

            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _InvoiceRepository.DeleteAsync((int)id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsInvoiceExist(int id)
        {
            return await _InvoiceRepository.AnyAsync(id);
        }

        public async Task<IActionResult> GenerateItemsExcelModifications(int id, InvoiceStatus status)
        {
            var templateBytes = await _InvoiceRepository.GenerateExcelForInvoiceItemsModifications(id, status);
            var invoiceNumber = await _InvoiceRepository.GetInvoiceNumberAsync(id);
            return File(templateBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Invoice_For_Modifications_{invoiceNumber ?? string.Empty}.xlsx");
        }


        [HttpPost]
        public async Task<IActionResult> UploadModifiedRecords(UploadModifiedRecords model)
        {
            if (ModelState.IsValid)
            {

                var result = await _InvoiceRepository.UploadModifiedRecordsAsync(model);
                if (result)
                {
                    return Json(new { succeeded = true });

                }

                return Json(new { succeeded = false, msg = "An error occurred" });


            }
            return Json(new { succeeded = false, msg = "An error occurred" });


        }
    }
}