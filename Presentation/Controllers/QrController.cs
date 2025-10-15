using Application.Service.Helpers;
using Microsoft.AspNetCore.Mvc;
using Application.Service.Interface;
using Application.ViewModels.Users;
using Data.Service;
using Domain.Models;
using Domain.Models.Distributor;
using Domain.Models.Expenses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;


namespace Presentation.Controllers
{
    [Authorize]
    public class QrController : Controller
    {
        public readonly IDistributorService _distributorService;
        public readonly IDistributorClientService _distributorClientService;
        public readonly UserManager<ApplicationUser> _userManager;

        public QrController(IDistributorService distributorService, IDistributorClientService distributorClientService,
            UserManager<ApplicationUser> userManager)
        {
            _distributorService = distributorService;
            _distributorClientService = distributorClientService;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> Accept(string language)
        {
            try
            {
                var code = Request.Cookies["dc"];
                if (string.IsNullOrWhiteSpace(code)) return BadRequest();

                var qrCodeType = HelperMethods.Decrypt<DistributorCustomerSettingVM>(code, Config.EncryptKey);
                if (qrCodeType == null)
                    return BadRequest("Expired/invalid");

                var allow = await _distributorClientService.ValidateQrCode(qrCodeType);
                if (!allow)
                {
                    return Ok(new { status = "false" });
                }

                // Associate distributor with the current user (must be logged in)
                var currentUserId = HelperMethods.GetUserId(User);
                if (currentUserId is null) return Unauthorized();

                var user = await _userManager.FindByIdAsync(currentUserId);
                if (user == null || user.UserInfo == null) return BadRequest();

                var distributorInfo = await _distributorService.GetDistributorAsync(qrCodeType.Id);
                if (distributorInfo == null || distributorInfo.Distributor == null) return BadRequest();

                var result = await _distributorClientService.AddAsync(new DistributorClient
                {
                    DistributorId = (int)distributorInfo.Distributor.Id!,
                    FullName = user.UserInfo.FullName,
                    Email = user.Email,
                    Mobile = user.UserInfo.Mobile,
                    Policy = qrCodeType.Policy,
                    RecordTypes = qrCodeType.RecordTypes,
                    RecordLimit = qrCodeType.RecordLimit,
                    ReferenceNumber = qrCodeType.ReferenceNumber,
                    Status = Status.Pending,
                }, currentUserId);

                if (result)
                {
                    // clear cookies
                    Response.Cookies.Append("dc", "",
                        new CookieOptions
                        {
                            Expires = DateTimeOffset.UtcNow.AddMinutes(-1), Path = "/", HttpOnly = true,
                            Secure = Request.IsHttps,
                            SameSite = SameSiteMode.Lax,
                            IsEssential = true, // required for auth to work

                        });
                    Response.Cookies.Append("dc_prompted", "",
                        new CookieOptions
                        {
                            Expires = DateTimeOffset.UtcNow.AddMinutes(-1), Path = "/", HttpOnly = true,
                            Secure = Request.IsHttps,
                            SameSite = SameSiteMode.Lax,
                            IsEssential = true, // required for auth to work

                        });

                    return Ok(new { status = "ok" });
                }
            }
            catch (Exception e)
            {
            }

            return Ok(new { status = "false" });
        }


        [HttpPost]
        public async Task<IActionResult> Dismiss(string language)
        {
            Response.Cookies.Append("dc", "",
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddMinutes(-1), Path = "/", HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    IsEssential = true, // required for auth to work

                });
            Response.Cookies.Append("dc_prompted", "",
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddMinutes(-1), Path = "/", HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    IsEssential = true, // required for auth to work

                });

            return Ok();
        }
    }
}