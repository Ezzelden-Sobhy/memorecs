using Admin.Controllers.Base;
using Application.Service.Interface;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.ActionResults;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin))]
    public class LogsController : LoggedControllerBase
    {
        private readonly ILogService _logService;


        public LogsController(ILogService logService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(logService, mediator, httpContext, userManager)
        {
            _logService = logService;
        }


        public IActionResult Index()
        {
            return View(new LogViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _logService.GetLogs(param);

                return new JsonResult(new JqueryDataTablesResult<LogViewModel>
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

        public async Task<IActionResult> LogsExcel(string language = "en")
        {

            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _logService.GetLogs(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return new JqueryDataTablesExcelResult<LogViewModel>(results.Items, "Logs", "Logs");
        }

        public async Task<IActionResult> LogsPrintTable(string language = "en")
        {
            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _logService.GetLogs(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return PartialView("_LogsPrintTable", results.Items);
        }



    }
}
