using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Error;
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
    public class ErrorsController : LoggedControllerBase
    {
        private readonly IErrorService _ErrorService;


        public ErrorsController(IErrorService ErrorService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(ErrorService, mediator, httpContext, userManager)
        {
            _ErrorService = ErrorService;
        }


        public IActionResult Index()
        {
            return View(new ErrorVM());
        }

        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _ErrorService.Get(param);

                return new JsonResult(new JqueryDataTablesResult<ErrorVM>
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

        public async Task<IActionResult> ErrorsExcel(string language = "en")
        {

            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _ErrorService.Get(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return new JqueryDataTablesExcelResult<ErrorVM>(results.Items, "Errors", "Errors");
        }

        public async Task<IActionResult> ErrorsPrintTable(string language = "en")
        {
            var param = HttpContext.Session.GetString(nameof(JqueryDataTablesParameters));

            var results = await _ErrorService.Get(JsonConvert.DeserializeObject<JqueryDataTablesParameters>(param));

            return PartialView("_ErrorsPrintTable", results.Items);
        }



    }
}
