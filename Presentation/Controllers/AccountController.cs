using Application.Service.Interface;
using Application.ViewModels.AccountViewModels;
using Application.ViewModels.Users;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reCAPTCHA.AspNetCore;

namespace Presentation.Controllers
{
    public class AccountController : Controller
    {
        private readonly IRecaptchaService _recaptcha;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IUserService _userService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AccountController(IRecaptchaService recaptcha, UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, IUserService userService,
            IHttpContextAccessor httpContextAccessor)
        {
            _recaptcha = recaptcha;
            _userManager = userManager;
            _signInManager = signInManager;
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public IActionResult Reg(string? dc = null)
        {
            if (string.IsNullOrWhiteSpace(dc))
            {
                return NotFound();
            }

            if (_httpContextAccessor.HttpContext != null)
            {
                _httpContextAccessor.HttpContext.Response.Cookies.Append("dc", dc, new CookieOptions
                {
                    HttpOnly = true, // safer, JS can't read
                    Secure = true, // HTTPS only (ok for localhost:7218)
                    SameSite = SameSiteMode.Lax, // fine for same-site login redirect
                    Expires = DateTimeOffset.UtcNow.AddMinutes(20),
                    IsEssential = true, // required for auth to work
                    Path = "/"
                });
                Response.Cookies.Append("dc_prompted", "",
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddMinutes(-1), Path = "/", HttpOnly = true,
                        Secure = Request.IsHttps,
                        SameSite = SameSiteMode.Lax,
                        IsEssential = true, // required for auth to work
                    });
            }

            return RedirectToAction("Index", "Profile");
            //  return RedirectToAction("Index", "Profile");
        }

        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var recaptcha = await _recaptcha.Validate(Request);
                if (!recaptcha.success)
                {
                    ModelState.AddModelError(string.Empty,
                        "There was an error validating recaptcha. Please try again!");
                    return View(model);
                }

                var reault = await _userService.AddDashboardUserAsync(new RegisterDashboardVM
                {
                    Email = model.Email,
                    UserInfo = new UserInfoVM()
                    {
                        Mobile = model.Mobile,
                        FullName = model.FullName,
                        FirstName = model.FullName,
                        BirthDay = DateTime.UtcNow,
                        UserType = UserType.User
                    },
                    Password = model.Password,
                    ConfirmPassword = model.ConfirmPassword,
                    Role = new List<string>()
                    {
                        "User"
                    }
                });

                if (reault.Succeeded)
                {
                    var userToLogin = await _userManager.FindByEmailAsync(model.Email);
                    if (userToLogin != null)
                    {
                        var result = await _signInManager
                            .PasswordSignInAsync(userToLogin, model.Password, false, lockoutOnFailure: false)
                            .ConfigureAwait(false);
                        if (result.Succeeded)
                        {
                            if (returnUrl != null)
                            {
                                returnUrl = returnUrl.Contains("?") ? returnUrl + "&sl=true" : returnUrl + "?sl=true";
                                return Redirect(returnUrl);
                            }

                            return RedirectToAction("Index", "Home");
                        }
                    }
                }

                if (reault.Errors.Any())
                {
                    foreach (var error in reault.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid register attempt.");
                }
            }

            return View(model);
        }

        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            return View();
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
                    ModelState.AddModelError(string.Empty,
                        "There was an error validating recatpcha. Please try again!");
                    return View(model);
                }

                var user = await _userManager.Users
                    .Where(e => e.Active && e.Deleted != true && e.Email.ToLower() == model.Email.ToLower())
                    .FirstOrDefaultAsync();
                if (user != null)
                {
                    var result = await _signInManager
                        .PasswordSignInAsync(user, model.Password, false, lockoutOnFailure: false)
                        .ConfigureAwait(false);
                    if (result.Succeeded)
                    {
                        if (returnUrl != null)
                        {
                            returnUrl = returnUrl.Contains("?") ? returnUrl + "&sl=true" : returnUrl + "?sl=true";
                            return Redirect(returnUrl);
                        }

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return View(model);
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        public IActionResult NewPassword()
        {
            return View();
        }
    }
}