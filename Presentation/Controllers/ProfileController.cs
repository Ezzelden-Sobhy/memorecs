using System.Security.Claims;
using System.Text;
using Application.Service.Helpers;
using Application.Service.Interface;
using Application.ViewModels.Record;
using Data.Service;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDistributorClientService _distributorClient;
        private readonly IRecordService _recordService;
        private readonly IErrorService _errorService;

        public ProfileController(UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor, IDistributorClientService distributorClient,
            IRecordService recordService, IErrorService errorService)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _distributorClient = distributorClient;
            _recordService = recordService;
            _errorService = errorService;
        }


        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                var getDistributorRequest = await _distributorClient.GetRequests(user.Id);
                ViewBag.Name = user.UserInfo?.FullName;
                ViewBag.Email = user.Email;
                ViewBag.PhoneNumber = user.PhoneNumber;
                ViewData["Requests"] = getDistributorRequest;
            }


            return View();
        }

        public IActionResult Password()
        {
            return View();
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = _userManager.GetUserId(User);
            
            var record = await _recordService.GetRecordsByOwnerId(userId);
            ViewData["Records"] = record;

            return View();
        }


        public async Task<IActionResult> DownloadQrCode(string token)
        {
            var userId = _userManager.GetUserId(User);
            var record = await _recordService.GetRecordByOwnerId(userId, token);
            if (record == null)
            {
                return NotFound();
            }

            var base64Code = Convert.ToBase64String(Encoding.UTF8.GetBytes(record.RecordLink))
                .TrimEnd('=').Replace('+', '-')
                .Replace('/', '_');
            var link = Config.Website + Config.RecordPath + base64Code;
            var qrImage = HelperMethods.GenerateQRCodeImage(link, record.InvoiceItemWithRecordId.ToString());
            return File(qrImage, "image/png", $"QRCode_{record.InvoiceItemWithRecordId}.png");
        }


        public async Task<IActionResult> DeleteQrCode(string token)
        {
            var userId = _userManager.GetUserId(User);
            var record = await _recordService.DeleteRecordAsync(userId, token);
            if (record)
            {
                TempData["QrCodeDeleted"] = "true";
            }

            return RedirectToAction("Dashboard", "Profile");
        }


        [HttpGet]
        public async Task<IActionResult> AddQrCode(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction("Index", "Home");
            }

            RecordVM? record = null;
            try
            {
                record = await _recordService.GetRecordByTokenAsync(Extantion.Decode(token));
                var userId = _userManager.GetUserId(User);
                if (record != null && !string.IsNullOrWhiteSpace(userId))
                {
                    var result = await _recordService.AddRecordToUser(record.Id, userId, Extantion.Decode(token));
                    if (result)
                    {
                        TempData["QrCodeAddedToAccount"] = "true";
                        return RedirectToAction("Index", "Record", new { token });
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                var message = $"Error retrieving record by QR code: {token}";
                var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                var ip = Config.GetIpAddress(_httpContextAccessor);
                await _errorService.AddAsync(ex, ip, path, message);
            }

            return RedirectToAction("Index", "Home");
        }
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestEditRecord(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction("Dashboard", "Profile");
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrWhiteSpace(userId))
                {
                    var result = await _recordService.RequestEditRecord(Extantion.Decode(token), userId);
                    if (result)
                    {
                        return Ok(new { status = "success" , token });
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                var message = $"Error retrieving record by QR code: {token}";
                var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                var ip = Config.GetIpAddress(_httpContextAccessor);
                await _errorService.AddAsync(ex, ip, path, message);
            }

            return Ok(new { status = "failed" });

        }
    }
}