using Admin.Controllers.Base;
using Application.Service.Interface;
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
    [RequiredRoles(nameof(Roles.Admin))]
    public class PatnerRegistrationController : LoggedControllerBase
    {
        private readonly IPartnerRegistrationService _partnerRegistrationService;


        public PatnerRegistrationController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IPartnerRegistrationService partnerRegistrationService)
            : base(partnerRegistrationService, mediator, httpContext, userManager)
        {
            _partnerRegistrationService = partnerRegistrationService;
        }


        public IActionResult Index()
        {
            return View(new PartnerRegistrationDataTable());
        }

        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _partnerRegistrationService.GetFeedbackDataTableAsync(param);

                return new JsonResult(new JqueryDataTablesResult<PartnerRegistrationDataTable>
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
