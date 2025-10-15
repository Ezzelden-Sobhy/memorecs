using Admin.Controllers.Base;
using Application.Service.Interface;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin))]
    public class PartnersController : LoggedControllerBase
    {
        private readonly IPartnerService _PartnerRepository;


        public PartnersController(IPartnerService PartnerService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(PartnerService, mediator, httpContext, userManager)
        {
            _PartnerRepository = PartnerService;
        }


        // GET: PartnerController
        public async Task<ActionResult> Index()
        {

            return View(await _PartnerRepository.GetAllAsync());
        }



        public async Task<bool> IsPartnerExist(int id)
        {
            return await _PartnerRepository.AnyAsync(id);
        }
    }
}
