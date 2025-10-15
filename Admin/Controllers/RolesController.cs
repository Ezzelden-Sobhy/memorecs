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
    public class RolesController : LoggedControllerBase
    {
        private readonly IRoleService _roleService;

        public RolesController(IRoleService roleService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext)
            : base(roleService, mediator, httpContext, userManager)
        {
            _roleService = roleService;
        }

        public async Task<IActionResult> Index()
        {

            return View(await _roleService.GetAllRoleVMAsync());
        }



        public async Task<IActionResult> Create()
        {
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoleVM model)
        {

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _roleService.AddAsync(model);
                    if (result)
                    {

                        return RedirectToAction(nameof(Index));
                    }
                }
                catch
                {
                }

            }


            return View(model);

        }


        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }
            var roleVM = await _roleService.GetAsync(id);
            if (roleVM == null)
            {
                return NotFound();

            }
            return View(roleVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, RoleVM model)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var result = await _roleService.UpdateAsync(model);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index));
                    }

                }
                catch (Exception ex)
                {

                }
            }

            return View(model);
        }


    }
}
