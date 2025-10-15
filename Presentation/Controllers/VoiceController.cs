using Application.Service.Helpers;
using Application.Service.Interface;
using Application.ViewModels.Record;
using Data.Service;
using Domain.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers

{
    public class VoiceController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IErrorService _errorService;
        private readonly IRecordService _recordService;
      
        private readonly IHostEnvironment _env;

        public VoiceController(IHttpContextAccessor httpContextAccessor, IRecordService recordService,
            IErrorService errorService, IHostEnvironment hostEnvironment)
        {
            _httpContextAccessor = httpContextAccessor;
            _recordService = recordService;
            _errorService = errorService;
            _env = hostEnvironment;
        }

        public IActionResult Index()
        {
            if (_httpContextAccessor.HttpContext.Request.Cookies["qrcode"] != null)
            {
                return View();
            }
            else
            {
                // If not, redirect to home page
                return RedirectToAction("Index", "Home");
            }
        }


        public async Task<IActionResult> Record(string? token)
        {
            ViewBag.ScriptVoiceRecordJs =
                _env.IsDevelopment() ? Config.NormalVoiceRecordJs : Config.MinifyVoiceRecordJs;
            ViewBag.ScriptRecordJs = _env.IsDevelopment() ? Config.NormalRecordJs : Config.MinifyRecordJs;
            // 2. Handle missing QR code gracefully
            if (token == null)
            {
                // Inform the user and redirect to a designated error page or home page
                TempData["Message"] = "QR code not found. Please try again.";
                return RedirectToAction("Error", "Home"); // Or "Index", "Home" based on preference
            }

            // 3. Retrieve record efficiently (consider caching)
            RecordVM? record;
            try
            {
                record = await _recordService.GetRecordByTokenAsync(Extantion.Decode(token));
            }
            catch (Exception ex)
            {
                // Log the exception for debugging
                var message = $"Error retrieving record by QR code: {token}";
                var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                var ip = Config.GetIpAddress(_httpContextAccessor);
                await _errorService.AddAsync(ex, ip, path, message);
                // Handle potential record retrieval errors gracefully
                TempData["Message"] = "An error occurred while retrieving the record. Please try again later.";
                return RedirectToAction("Error", "Home"); // Or "Index", "Home" based on preference
            }

            // 4. Handle missing record scenario
            if (record == null)
            {
                // Inform the user that the record was not found
                TempData["Message"] = "No record found with the provided QR code.";
                return View();
            }

            // 5. Display the record
            ViewData["Record"] = record;
            return View();
        }


        public async Task<IActionResult> UploadRecord(IFormFile file, string token)
        {
            var fileName = Guid.NewGuid().ToString().Replace("-", "") + Path.GetExtension(file.FileName);
            var uploaderResult = await HelperMethods.PutVoiceObject(file, Config.AWSFilePath + fileName,
                Config.AWSBucketAssets, "audio/mp3");
            if (uploaderResult.Item1)
            {
                var _link = Config.AWSFilePath + fileName;
                var updateRecordSrcResult = await _recordService.UpdateRecordSRC(Extantion.Decode(token), _link);
                return Json(new { status = updateRecordSrcResult ? "success" : "failed" });
            }

            if (uploaderResult.Item2 != null)
            {
                var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                var ip = Config.GetIpAddress(_httpContextAccessor);
                await _errorService.AddAsync(uploaderResult.Item2, ip, path);
                return Json(new { status = "failed", message = uploaderResult.Item2.Message });
            }

            return Json(new { status = "failed" });
        }

        [HttpPost]
        public async Task<IActionResult> SaveLink(RecordLinkVm model, string token)
        {
            if (ModelState.IsValid)
            {
                var updateRecordLinkResult =
                    await _recordService.UpdateRecordLink(Extantion.Decode(token), model.LinkURL);
                return Json(new { status = updateRecordLinkResult ? "success" : "failed" });
            }

            return Json(new { status = "failed" });
        }


        public async Task<IActionResult> VisitLink(string token)
        {
            var link =await _recordService.VisitRecordLink(Extantion.Decode(token));
            if (link != null)
            {
                return Redirect(link);
            }

            return RedirectToAction("Index", "Home");
        }


        public async Task<IActionResult> DeleteRecord(string token)
        {
            var record = await _recordService.GetRecordByTokenAsync(Extantion.Decode(token));
            if (record is { Master: true })
            {
                var result = await _recordService.DeleteVoiceAsync(record.Id, Config.AdminUserId);

                return Json(new { status = result ? "success" : "failed" });
            }

            return Json(new { status = "failed" });
        }

        public IActionResult Recorded()
        {
            return View();
        }
    }
}