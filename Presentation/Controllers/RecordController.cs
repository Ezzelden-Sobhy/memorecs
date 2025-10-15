using System.Security.Claims;
using Application.Service.Interface;
using Application.ViewModels.Record;
using Data.Service;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Filters;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [ServiceFilter(typeof(TokenGuardFilter))]
    public class RecordController : Controller
    {
        private readonly IHostEnvironment _env;
        private readonly IRecordService _recordService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IErrorService _errorService;
        private readonly IRecordPictureService _recordPictureService;
        private readonly IRecordVideoService _recordVideoService;

        public RecordController(IHostEnvironment env, IRecordService recordService,
            IHttpContextAccessor httpContextAccessor, IErrorService errorService,
            IRecordPictureService recordPictureService, IRecordVideoService recordVideoService)
        {
            _env = env;
            _recordService = recordService;
            _httpContextAccessor = httpContextAccessor;
            _errorService = errorService;
            _recordPictureService = recordPictureService;
            _recordVideoService = recordVideoService;
        }

        public async Task<IActionResult> Index(string? token = null, bool? sl = false, string? language = "en")
        {
            if (sl != null && !sl.Value && (User.Identity == null || !User.Identity.IsAuthenticated))
            {
                return RedirectToAction("Login", "Account", new { returnUrl = $"/{language}/Record/Index/{token}" });
            }

            ViewBag.Token = token;
            RecordVM? record = await GetRecordInfo(token);
            if (record == null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["RecordSettings"] = record.RecordSetting;
            ViewData["RecordHasUser"] = record.OwnerById != null;
            ViewData["Record"] = record;
            return View();
        }

        public async Task<IActionResult> Voice(string? token = null)
        {
            ViewBag.Token = token;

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

            RecordVM? record = await GetRecordInfo(token);
            if (record == null)
            {
                return RedirectToAction("Index", "Home");
            }

            //allow to record voice
            if (!AllowToVisit(record, RecordType.Voice))
            {
                return RedirectToAction("Index", new { token = token, sl = true });
            }

            // 5. Display the record
            ViewData["Record"] = record;
            ViewData["RecordSettings"] = record.RecordSetting;
            ViewData["RecordHasUser"] = record.OwnerById != null;

            return View();
        }

        public async Task<IActionResult> Video(string? token = null)
        {
            ViewBag.Token = token;

            RecordVM? record = await GetRecordInfo(token);
            if (record == null)
            {
                return RedirectToAction("Index", "Home");
            }

            //allow to record voice
            if (!AllowToVisit(record, RecordType.Video))
            {
                return RedirectToAction("Index", new { token = token, sl = true });
            }

            ViewData["Record"] = record;
            ViewData["RecordSettings"] = record.RecordSetting;
            ViewData["RecordHasUser"] = record.OwnerById != null;

            return View();
        }

        public async Task<IActionResult> Images(string? token = null)
        {
            ViewBag.Token = token;
            RecordVM? record = await GetRecordInfo(token);
            if (record == null)
            {
                return RedirectToAction("Index", "Home");
            }

            //allow to record voice
            if (!AllowToVisit(record, RecordType.Image))
            {
                return RedirectToAction("Index", new { token = token, sl = true });
            }

            ViewData["Record"] = record;
            ViewData["RecordSettings"] = record.RecordSetting;
            ViewData["RecordHasUser"] = record.OwnerById != null;

            return View();
        }

        public async Task<IActionResult> Note(string? token = null)
        {
            ViewBag.Token = token;
            RecordVM? record = await GetRecordInfo(token);
            if (record == null)
            {
                return RedirectToAction("Index", "Home");
            }

            //allow to record voice
            if (!AllowToVisit(record, RecordType.Note))
            {
                return RedirectToAction("Index", new { token = token, sl = true });
            }

            ViewData["Record"] = record;
            ViewData["RecordSettings"] = record.RecordSetting;
            ViewData["RecordHasUser"] = record.OwnerById != null;

            return View();
        }

        public async Task<IActionResult> Link(string? token = null)
        {
            ViewBag.Token = token;
            RecordVM? record = await GetRecordInfo(token);
            if (record == null)
            {
                return RedirectToAction("Index", "Home");
            }

            //allow to record voice
            if (!AllowToVisit(record, RecordType.URL))
            {
                return RedirectToAction("Index", new { token = token, sl = true });
            }

            ViewData["Record"] = record;
            ViewData["RecordSettings"] = record.RecordSetting;
            ViewData["RecordHasUser"] = record.OwnerById != null;

            return View();
        }

        
        #region Voice
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetVoice(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null && record.Used)
                    {
                        return Json(new
                        {
                            status = "failed", message = "Voice section is locked. You can not reset the voice."
                        });
                    }
                    if (record != null && AllowToManage(record)&& !record.Used)
                    {
                        

                        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        var result = await _recordService.ResetVoiceAsync(record.Id, Extantion.Decode(token), userId);
                        if (result)
                        {
                            return Json(new { status = "success" });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error delete record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                }
            }

            return Json(new { status = "failed", message = "Error reset voice" });
        }
        #endregion
        #region Images

        [HttpPost]
        public async Task<IActionResult> AddImage(string token, string image)
        {
            if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(image))
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null && AllowToManage(record))
                    {
                        var result = await _recordPictureService.AddAsync(record.Id, image);
                        return Json(result);
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error add record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                }
            }

            return Json(false);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PublishImage([FromForm] string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                try
                {
                    var record = await GetRecordInfo(token);
                    if (record != null && AllowToManage(record) && !record.PublishImage)
                    {
                        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                        var result = await _recordService.PublishImageAsync(Extantion.Decode(token), currentUserId);
                        if (result)
                        {
                            return Json(new { status = "success" });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error add record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                }
            }

            return Json(new
            {
                status = "failed", message = "An error occurred while publishing the image. Please try again later."
            });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteImage(string token, int imageId)
        {
            if (!string.IsNullOrEmpty(token) && imageId > 0)
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null && AllowToManage(record)&& !record.Used)
                    {
                        if (record.PublishImage)
                        {
                            return Json(new
                            {
                                status = "failed", message = "Image section is published. You can not delete the image."
                            });
                        }

                        var result = await _recordPictureService.DeleteAsync(imageId, record.Id);
                        if (result)
                        {
                            return Json(new { status = "success" });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error delete record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                }
            }

            return Json(new { status = "failed", message = "Error delete image" });
        }


        [HttpPost]
        public async Task<IActionResult> UpdateImageOrder(string token, [FromBody] List<RecordPictureOrderVM> newOrder)
        {
            if (!string.IsNullOrEmpty(token) && newOrder.Any())
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null && AllowToManage(record) && !record.PublishImage)
                    {
                        var result = await _recordPictureService.UpdateListAsync(newOrder, record.Id);
                        return Json(result);
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error update record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                }
            }

            return Json(false);
        }


        [HttpGet]
        public async Task<IActionResult> GetImages(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null)
                    {
                        var result = await _recordPictureService.GetAllByRecordIdAsync(record.Id);
                        return Json(new { status = "success", data = result, published = (record.Used || record.PublishImage) });
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error retrieving record images: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                    return Json(new
                    {
                        status = "error",
                        message = "An error occurred while retrieving the images. Please try again later."
                    });
                }
            }

            return Json(new { status = "error" });
        }
        
        
             

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetImages(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null && record.Used)
                    {
                        return Json(new
                        {
                            status = "failed", message = "Image section is locked. You can not reset the images."
                        });
                    }
                    if (record != null && AllowToManage(record)&& !record.Used)
                    {
                        

                        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        var result = await _recordService.ResetImagesAsync(record.Id, Extantion.Decode(token), userId);
                        if (result)
                        {
                            return Json(new { status = "success" });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error reset record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                }
            }

            return Json(new { status = "failed", message = "Error reset images" });
        }

        #endregion

        #region Videos

        [HttpPost]
        public async Task<IActionResult> AddVideo(string token, string video)
        {
            if (!string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(video))
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null && AllowToManage(record)&& !record.PublishVideo)
                    {
                        var result = await _recordVideoService.AddAsync(record.Id, video);
                        return Json(result);
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error add record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                }
            }

            return Json(false);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PublishVideo([FromForm] string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                try
                {
                    var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var record = await GetRecordInfo(token);
                    if (record != null && AllowToManage(record))
                    {
                        var result = await _recordService.PublishVideoAsync(Extantion.Decode(token), currentUserId);
                        if (result)
                        {
                            return Json(new { status = "success" });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error add record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                    return RedirectToAction("Error", "Home"); // Or "Index", "Home" based on preference
                }
            }

            return Json(new
            {
                status = "failed", message = "An error occurred while publishing the video. Please try again later."
            });
        }

        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Lock([FromForm] string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                try
                {
                    var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var record = await GetRecordInfo(token);
                    if (record != null && AllowToManage(record)&& !record.Used)
                    {
                        var allowLock  =( record.PublishVoice || record.PublishImage || record.PublishVideo || record.PublishLink);
                        if (!allowLock)
                        {
                            return Json(new
                            {
                                status = "failed", message = "You must publish at least one section before locking the record."
                            });
                        }
                        var result = await _recordService.LockRecordAsync(Extantion.Decode(token), currentUserId);
                        if (result)
                        {
                            return Json(new { status = "success" });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error lock record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                }
            }

            return Json(new
            {
                status = "failed", message = "An error occurred while locking the record. Please try again later."
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetVideos(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null && record.Used)
                    {
                        return Json(new
                        {
                            status = "failed", message = "Video section is locked. You can not reset the video."
                        });
                    }
                    if (record != null && AllowToManage(record)&& !record.Used)
                    {
                        

                        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        var result = await _recordService.ResetVideosAsync(record.Id, Extantion.Decode(token), userId);
                        if (result)
                        {
                            return Json(new { status = "success" });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error reset record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                }
            }

            return Json(new { status = "failed", message = "Error reset video" });
        }
        
        
     
        [HttpPost]
        public async Task<IActionResult> DeleteVideo(string token, int videoId)
        {
            if (!string.IsNullOrEmpty(token) && videoId > 0)
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null && AllowToManage(record)&& !record.PublishVideo)
                    {
                        if (record.PublishVideo)
                        {
                            return Json(new
                            {
                                status = "failed", message = "Video section is published. You can not delete the video."
                            });
                        }

                        var result = await _recordVideoService.DeleteAsync(videoId, record.Id);
                        if (result)
                        {
                            return Json(new { status = "success" });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error delete record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                }
            }

            return Json(new { status = "failed", message = "Error delete video" });
        }

   


        [HttpPost]
        public async Task<IActionResult> UpdateVideoOrder(string token, [FromBody] List<RecordVideoOrderVM> newOrder)
        {
            if (!string.IsNullOrEmpty(token) && newOrder.Any())
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null && AllowToManage(record)&& !record.PublishVideo)
                    {
                        var result = await _recordVideoService.UpdateListAsync(newOrder, record.Id);
                        return Json(result);
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error update record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                }
            }

            return Json(false);
        }

        [HttpGet]
        public async Task<IActionResult> GetVideos(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null)
                    {
                        var result = await _recordVideoService.GetAllByRecordIdAsync(record.Id);
                        return Json(new { status = "success", data = result, published = record.PublishVideo });
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error retrieving record videos: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                    return Json(new
                    {
                        status = "error",
                        message = "An error occurred while retrieving the videos. Please try again later."
                    });
                }
            }

            return Json(new { status = "error" });
        }

        #endregion
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetLink(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                // 3. Retrieve record efficiently (consider caching)
                RecordVM? record;
                try
                {
                    record = await GetRecordInfo(token);
                    if (record != null && record.Used)
                    {
                        return Json(new
                        {
                            status = "failed", message = "Link section is locked. You can not reset the link."
                        });
                    }
                    if (record != null && AllowToManage(record)&& !record.Used)
                    {
                        

                        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        var result = await _recordService.ResetLinkAsync(record.Id, Extantion.Decode(token), userId);
                        if (result)
                        {
                            return Json(new { status = "success" });
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception for debugging
                    var message = $"Error reset record by QR code: {token}";
                    var path = _httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerPathFeature>()?.Path;
                    var ip = Config.GetIpAddress(_httpContextAccessor);
                    await _errorService.AddAsync(ex, ip, path, message);
                    // Handle potential record retrieval errors gracefully
                }
            }

            return Json(new { status = "failed", message = "Error reset link" });
        }

        private async Task<RecordVM?> GetRecordInfo(string token)
        {
            // 3. Retrieve record efficiently (consider caching)
            RecordVM? record = null;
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
            }

            return record;
        }

        private static bool IsPublishedForType(RecordVM r, RecordType t) => t switch
        {
            RecordType.Voice => r.PublishVoice,
            RecordType.Video => r.PublishVideo,
            RecordType.Image => r.PublishImage,
            RecordType.URL => r.PublishLink,
            //RecordType.Note  => r.PublishNote,
            _ => false
        };

        private bool AllowToVisit(RecordVM record, RecordType type)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isOwner = !string.IsNullOrEmpty(record.OwnerById) && record.OwnerById == currentUserId;
            var unowned = string.IsNullOrEmpty(record.OwnerById);
            var published = IsPublishedForType(record, type);

            if (isOwner) return true; // owner always allowed
            if (unowned) return true; // public/unowned
            return published; // non-owner needs publish
        }


        private bool AllowToManage(RecordVM record)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isOwner = !string.IsNullOrEmpty(record.OwnerById) && record.OwnerById == currentUserId;
            var unowned = string.IsNullOrEmpty(record.OwnerById);

            if (isOwner) return true; // owner always allowed
            if (unowned) return true; // public/unowned
            return false; // non-owner needs publish
        }
    }
}