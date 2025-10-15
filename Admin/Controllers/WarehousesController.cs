using System.Security.Claims;
using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Warehouse;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.ManageWarehouses))]
    public class WarehousesController : LoggedControllerBase
    {
        private readonly IWarehouseService _warehouseRepository;
        private readonly ICityService _cityRepository;
        private readonly ICountryService _countryService;

        public WarehousesController(IWarehouseService warehouseService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, ICountryService countryService, ICityService cityRepository)
            : base(warehouseService, mediator, httpContext, userManager)
        {
            _warehouseRepository = warehouseService;
            _countryService = countryService;
            _cityRepository = cityRepository;
        }


        // GET: WarehouseController


        public async Task<ActionResult> Index()
        {

            ViewBag.Countries = await _countryService.GetCountryselectListAsync();

            return View(new WareHouseDatatableVM());
        }


        [HttpPost]
        public async Task<IActionResult> LoadDatatable([FromBody] JqueryDataTablesParameters param, WareHouseFilter? filter)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));

                bool isSales = User.IsInRole(nameof(Roles.Sales));
                var results = new JqueryDataTablesPagedResults<WareHouseDatatableVM>();


                results = await _warehouseRepository.GetDatatableAsync(param, null, filter);

                return new JsonResult(new JqueryDataTablesResult<WareHouseDatatableVM>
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

        // GET: WarehouseController/Create
        public async Task<IActionResult> Create()
        {
            ViewData["Countries"] = await _countryService.GetCountrySelectListAsync();

            return View();
        }

        // POST: WarehouseController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(WarehouseVM warehouse)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    //check if name already exists
                    if (await _warehouseRepository.IsNameExistsAsync(warehouse.Name))
                    {
                        ModelState.AddModelError(nameof(warehouse.Name), "Name already exists");
                        ViewData["Countries"] = await _countryService.GetCountrySelectListAsync();
                        return View(warehouse);
                    }
                    
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    warehouse.CreatedById = currentUserId;
                    warehouse.UpdatedById = currentUserId;

                    var result = await _warehouseRepository.AddAsync(warehouse);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }

            ViewData["Countries"] = await _countryService.GetCountrySelectListAsync(warehouse.CountryId);

            return View(warehouse);

        }

        // GET: WarehouseController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Warehouse = await _warehouseRepository.GetWarehouseAsync(id);
            if (Warehouse == null)
            {
                return NotFound();

            }
            ViewData["Countries"] = await _countryService.GetCountrySelectListAsync(Warehouse.CountryId);

            return View(Warehouse);
        }

        // POST: WarehouseController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, WarehouseVM warehouse)
        {
            if (id != warehouse.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    //check if name already exists
                    if (await _warehouseRepository.IsNameExistsAsync(warehouse.Name))
                    {
                        ModelState.AddModelError(nameof(warehouse.Name), "Name already exists");
                        ViewData["Countries"] = await _countryService.GetCountrySelectListAsync();
                        return View(warehouse);
                    }
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    warehouse.UpdatedById = currentUserId;
                    var result = await _warehouseRepository.UpdateAsync(warehouse);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsWarehouseExist(warehouse.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["Countries"] = await _countryService.GetCountrySelectListAsync(warehouse.CountryId);

            return View(warehouse);
        }

        [HttpPost]
        public async Task<IActionResult> GetCities(List<int> countriesIds)
        {
            var citiesSelectList = await _cityRepository.GetCitiesByCountriesSelectListItemsAsync(countriesIds);
            return PartialView("_CitiesMultipleDropdown", citiesSelectList);
        }
        public async Task<JsonResult> JsonDelete(int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _warehouseRepository.DeleteAsync((int)id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsWarehouseExist(int id)
        {
            return await _warehouseRepository.AnyAsync(id);
        }
    }
}