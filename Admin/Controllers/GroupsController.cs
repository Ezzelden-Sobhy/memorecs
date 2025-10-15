using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Group;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin))]
    public class GroupsController : LoggedControllerBase
    {
        private readonly IGroupService _GroupyRepository;
        private readonly IRecordService _recordService;


        public GroupsController(IGroupService GroupiesService, IMediator mediator, UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IRecordService recordService)
            : base(GroupiesService, mediator, httpContext, userManager)
        {
            _GroupyRepository = GroupiesService;
            _recordService = recordService;
        }


        // GET: GroupyController
        public async Task<ActionResult> Index(int partnerId)
        {

            return View(await _GroupyRepository.GetAllAsync(partnerId));
        }


        // GET: GroupyController/Create
        public async Task<IActionResult> Create(int partnerId)
        {
            return View(new GroupVM { PartnerId = partnerId });
        }


        // POST: GroupyController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(int partnerId, GroupVM Groupy)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Groupy.CreatedById = currentUserId;
                    Groupy.UpdatedById = currentUserId;
                    var result = await _GroupyRepository.AddAsync(Groupy);
                    if (result.Item1)
                    {
                        Groupy.Id = result.Item2;
                        return RedirectToAction(nameof(Index), new { partnerId });
                    }
                }
                catch
                {
                }

            }


            return View(Groupy);

        }

        // GET: GroupyController/Edit/5
        public async Task<ActionResult> Edit(int id, int partnerId)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var Groupy = await _GroupyRepository.GetGroupAsync(id);
            if (Groupy == null)
            {
                return NotFound();

            }
            return View(Groupy);
        }

        // POST: GroupyController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, int partnerId, GroupVM Groupy)
        {
            if (id != Groupy.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    Groupy.UpdatedById = currentUserId;
                    var result = await _GroupyRepository.UpdateAsync(Groupy);
                    if (result)
                    {
                        return RedirectToAction(nameof(Index), new { partnerId });
                    }

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!(await IsGroupExist(Groupy.Id)))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(Groupy);
        }


        public async Task<JsonResult> JsonDelete(int partnerId, int? id)
        {
            if (id == null)
            {
                return Json("Failed");

            }
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _GroupyRepository.DeleteAsync((int)id, currentUserId);
            if (result)
            {


                return Json("Removed");
            }
            return Json("Failed");
        }

        public async Task<bool> IsGroupExist(int id)
        {
            return await _GroupyRepository.AnyAsync(id);
        }
    }
}
