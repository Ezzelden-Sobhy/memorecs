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
    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.WebEditor))]
    public class FeedbackController : LoggedControllerBase
    {
        private readonly IFeedbackService _feedbackService;


        public FeedbackController(IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IFeedbackService feedbackService)
            : base(feedbackService, mediator, httpContext, userManager)
        {
            _feedbackService = feedbackService;
        }


        public IActionResult Index()
        {
            return View(new FeedbackDataTable());
        }

        [HttpPost]
        public async Task<IActionResult> FeedbackLoadTable([FromBody] JqueryDataTablesParameters param)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _feedbackService.GetFeedbackDataTableAsync(param);

                return new JsonResult(new JqueryDataTablesResult<FeedbackDataTable>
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
