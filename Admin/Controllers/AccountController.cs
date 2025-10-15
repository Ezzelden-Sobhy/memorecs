using Application.Service.Interface;
using Application.ViewModels.AccountViewModels;
using Application.ViewModels.Logins;
using Application.ViewModels.LoginsHistory;
using Application.ViewModels.Users;
using Data.Service;
using Domain.Models;
using Domain.Models.Constants;
using Domain.Models.LoginsHistory;
using IoC;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using reCAPTCHA.AspNetCore;

namespace Admin.Controllers
{
    //[RequiredRoles(new string[] { "Admin", "Editor", "Manage Users" })]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        
        private readonly ILogger _logger;
        private readonly IUserService _userService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ILoginHistoryService _loginHistoryService;
        private readonly IHttpContextAccessor _httpContext;
        private readonly ILoginTrackService _loginTrackService;
        private readonly IRecaptchaService _recaptcha;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger,
            IStringLocalizer<SharedResource> localizer, RoleManager<ApplicationRole> roleManager, IUserService userService, ILoginHistoryService loginHistoryService, IHttpContextAccessor httpContext, ILoginTrackService loginTrackService, IRecaptchaService recaptcha)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _localizer = localizer;
            _roleManager = roleManager;
            _userService = userService;
            _loginHistoryService = loginHistoryService;
            _httpContext = httpContext;
            _loginTrackService = loginTrackService;
            _recaptcha = recaptcha;
        }

        [TempData]
        public string ErrorMessage { get; set; }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            var model = new LoginViewModel
            {
                //ReturnUrl = returnUrl,
                //ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList()
            };

            ViewData["ReturnUrl"] = returnUrl;


            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> CreateUser()
        {
            await _roleManager.CreateAsync(new ApplicationRole { Id = Guid.NewGuid().ToString(), Name = "Admin" });
            await _roleManager.CreateAsync(new ApplicationRole { Id = Guid.NewGuid().ToString(), Name = "Editor" });

            await _userService.AddDashboardUserAsync(new RegisterDashboardVM
            {
                Email = "info@deve-design.com",
                UserInfo = new UserInfoVM()
                {
                    Mobile = "01122361139",
                    FullName = "Ezzelden Sophy",
                    FirstName = "Ezzelden Sophy",
                    BirthDay = DateTime.UtcNow,
                    UserType = UserType.Dashboard
                },
                Password = "e24528179###",
                ConfirmPassword = "e24528179###",
                Role = new List<string>()
                {
                    "Admin"
                }
            });
            await _userService.AddDashboardUserAsync(new RegisterDashboardVM
            {
                Email = "memad@deve-design.com",
                UserInfo = new UserInfoVM()
                {
                    Mobile = "01111111111",
                    FullName = "Mohamed Emad",
                    FirstName = "Mohamed Emad",
                    BirthDay = DateTime.UtcNow,
                    UserType = UserType.Dashboard
                },
                Password = "Mm.01271310939",
                ConfirmPassword = "Mm.01271310939",
                Role = new List<string>()
                {
                    "Admin"
                }
            });

            await _userService.AddDashboardUserAsync(new RegisterDashboardVM
            {
                Email = "abdelaziz@deve-design.com",
                UserInfo = new UserInfoVM()
                {
                    Mobile = "01222222222",
                    FullName = "Abdelaziz Shabban",
                    FirstName = "Abdelaziz Shabban",
                    BirthDay = DateTime.UtcNow,
                    UserType = UserType.Dashboard
                },
                Password = "zizod3QZ@1",
                ConfirmPassword = "zizod3QZ@1",
                Role = new List<string>()
                {
                    "Admin"
                }
            });


            return RedirectToAction("Login");
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {

            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var recaptcha = await _recaptcha.Validate(Request);
                if (!recaptcha.success)
                {
                    ModelState.AddModelError(string.Empty, "There was an error validating recatpcha. Please try again!");
                    return View(model);
                }

                var user = await _userManager.Users.Where(e => e.Active && e.Deleted != true && e.Email.ToLower() == model.Email.ToLower()).Include(s => s.UserRoles).ThenInclude(e => e.Role).FirstOrDefaultAsync().ConfigureAwait(false);
                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user, model.Password, false, lockoutOnFailure: false).ConfigureAwait(false);
                    if (result.Succeeded)
                    {
                        var sessionId = HttpContext.Session.Id;

                        await _loginTrackService.AddAsync(new LoginTrackVM { SessionId = sessionId, UserId = user.Id });

                        if (HttpContext.Session.IsAvailable)
                        {
                            var sessionName = Config.UserTrack;
                            byte[] value;
                            if (!HttpContext.Session.TryGetValue(sessionName, out value))
                            {
                                HttpContext.Session.SetString(sessionName, sessionId);
                            }
                            else
                            {
                                var affiliationIdCompare = HttpContext.Session.GetString(sessionName).Equals(sessionId);
                                if (!affiliationIdCompare)
                                {
                                    //HttpContext.Session.Clear();
                                    HttpContext.Session.SetString(sessionName, sessionId);
                                }
                            }
                        }

                        await _loginHistoryService.AddLoginHistory(new LoginHistoryVM
                        {
                            UserId = user.Id,
                            Status = LoginStatus.Succeeded,
                            Message = "Login succeeded",
                            IpAddress = Config.GetIpAddress(_httpContext)
                        });

                        if (await _userManager.IsInRoleAsync(user, nameof(Roles.Admin)))
                        {

                            return RedirectToAction("Dashboard", "Home");
                        }
                        else if (await _userManager.IsInRoleAsync(user, nameof(Roles.Stakeholder)))
                        {
                            return RedirectToAction("Details", "ManageStakeholders", new { stakeHolderId = user.Id });

                        }

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        await _loginHistoryService.AddLoginHistory(new LoginHistoryVM
                        {
                            UserId = user.Id,
                            Status = LoginStatus.Failed,
                            Message = "Login attempt failed",
                            IpAddress = Config.GetIpAddress(_httpContext)

                        });

                        ModelState.AddModelError(string.Empty, _localizer["Invalid login attempt."]);
                        return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, _localizer["Invalid login attempt."]);
                    return View(model);
                }
            }
            // If we got this far, something failed, redisplay form
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            _logger.LogInformation("User logged out.");
            return RedirectToAction("Login", "Account");

        }

    }
}
