using Application.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers

{
    public class PartnersController : Controller
    {
        private readonly IPartnerService _PartnerRepository;

        public PartnersController(IPartnerService partnerRepository)
        {
            _PartnerRepository = partnerRepository;
        }

        public async Task<IActionResult>  Index()
        {
            var partners = await _PartnerRepository.GetAllAsync(true);
            ViewData["Partners"] = partners;
            return View();
        }
    }
}
