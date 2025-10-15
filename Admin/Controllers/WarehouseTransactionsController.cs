using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Treasury;
using Application.ViewModels.Warehouse;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{

    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.ManageWarehouses))]

    public class WarehouseTransactionsController : LoggedControllerBase
    {

        private readonly IWarehouseTreasuryService _warehouseTreasuryService;
        private readonly IWarehouseTreasuryTransactionService _warehouseTreasuryTransactionService;
        public WarehouseTransactionsController(IWarehouseTreasuryTransactionService warehouseTreasuryTransactionService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IWarehouseTreasuryService warehouseTreasuryService)
           : base(warehouseTreasuryTransactionService, mediator, httpContext, userManager)
        {
            _warehouseTreasuryTransactionService = warehouseTreasuryTransactionService;
            _warehouseTreasuryService = warehouseTreasuryService;
        }
        public async Task<ActionResult> Index(int WarehouseId)
        {
            var warehouseTreasuryDetails = await _warehouseTreasuryService.GetWarehouseTreasuryDetailsVM(WarehouseId);
            return View(warehouseTreasuryDetails);

        }

        [HttpPost]
        public async Task<IActionResult> LoadTransactionsDatatable([FromBody] JqueryDataTablesParameters param, int warehouseId, ManageTreasuryFilter? filter = null)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));


                var results = await _warehouseTreasuryTransactionService.GetDatatableAsync(param, warehouseId, filter);


                return new JsonResult(new JqueryDataTablesResult<WareHouseTransDataTableVM>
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
    }
}
