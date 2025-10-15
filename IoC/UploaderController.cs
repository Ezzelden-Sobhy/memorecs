using Application.Service.Helpers;
using Data.Service;
using IoC.Services.Filters;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IoC
{
    [Produces("application/json")]
    [Route("api/Uploader/[action]")]
    public class UploaderController : Controller
    {
        private IWebHostEnvironment _environment;

        public UploaderController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }


        [HttpPost]
        [RequestSizeLimit(10L * 1024L * 1024L * 1024L)]
        [RequestFormLimits(MultipartBodyLengthLimit = 10L * 1024L * 1024L * 1024L)]
        [TypeFilter(typeof(AllowedExtensionsFilterAttribute), Arguments = new object[] { new string[] { ".webp", ".jpeg", ".jpg", ".png", ".jfif" } })]
        public async Task<IActionResult> Upload(IFormFile file, string? size = null)
        {
            try
            {

                var keyFile = Guid.NewGuid().ToString().Replace("-", "");
                var fileName = keyFile + Path.GetExtension(file.FileName);

                var resizeFileName = keyFile + Path.GetExtension(file.FileName);
                if (!string.IsNullOrWhiteSpace(size))
                    size = size + "/";
                var result = await HelperMethods.PutObject(file, Config.AWSImagePath + fileName, Config.AWSBucketAssets);
                if (result)
                {
                    Uploader upload = new Uploader();

                    var _link = Config.AWSImagePath + resizeFileName;
                    var _tempLink = Config.AWSImagePath + fileName;

                    upload.link = _link;
                    upload.tempLink = _tempLink;

                    if (string.IsNullOrWhiteSpace(upload.tempLink))
                    {
                        upload.tempLink = upload.link;
                    }
                    return Json(upload);
                }
                else
                {
                    return Json(new { error = "error" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { ex });
            }

        }

        [HttpPost]
        [TypeFilter(typeof(AllowedExtensionsFilterAttribute), Arguments = new object[] { new string[] { ".wav", ".mp3", ".mp4", ".webm", ".ogg", ".mov", ".webp", ".jpeg", ".jpg", ".csv", ".xlsx", ".xls", ".psd", ".doc", ".docx", ".png", ".pdf", ".bmp", ".svg", ".gif" } })]
        [RequestSizeLimit(10L * 1024L * 1024L * 1024L)]
        [RequestFormLimits(MultipartBodyLengthLimit = 10L * 1024L * 1024L * 1024L)]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            try
            {
                var fileName = Guid.NewGuid().ToString().Replace("-", "") + Path.GetExtension(file.FileName);
                var result = await HelperMethods.PutObject(file, Config.AWSFilePath + fileName, Config.AWSBucketAssets);
                if (result)
                {
                    var _link = Config.AWSFilePath + fileName;
                    Uploader upload = new Uploader();
                    upload.ex = Path.GetExtension(_link);
                    upload.link = _link;
                    if (string.IsNullOrWhiteSpace(upload.tempLink))
                    {
                        upload.tempLink = upload.link;
                    }
                    return Json(upload);
                }
                else
                {
                    return Json(new { error = "error" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { ex });
            }
        }

        
        [HttpPost]
        [TypeFilter(typeof(AllowedExtensionsFilterAttribute), Arguments = new object[] { new string[] { ".mp4", ".webm", ".mov", ".mkv", ".avi", ".wmv", ".m4v", ".mpeg", ".mpg", ".3gp", ".ts"} })]
        [AllowedVideoOnlyFilter(200 * 1024 * 1024)] // 200 MB
        [RequestSizeLimit(200 * 1024 * 1024)]       // 200 MB
        [RequestFormLimits(MultipartBodyLengthLimit = 200 * 1024 * 1024)] // 200 MB
        public async Task<IActionResult> UploadVideo(IFormFile file)
        {
            try
            {
                var generatedKey = Guid.NewGuid().ToString().Replace("-", "");
                var fileName = $"{generatedKey}/" + generatedKey+ Path.GetExtension(file.FileName);
                //uploads/videos/1234567890/main/1234567890.mp4
                var result = await HelperMethods.PutObject(file, Config.AWSFilePath +"videos/" + fileName, Config.AWSBucketAssets);
                if (result)
                {
                    var _link = Config.AWSFilePath +"videos/"+ fileName;
                    Uploader upload = new Uploader();
                    upload.ex = Path.GetExtension(_link);
                    upload.link = _link;
                    upload.thumbnail = $"/assets/{Config.AWSFilePath}extract/{generatedKey}/{generatedKey}.webp" ;
                    //delay 2 seconds to generate thumbnail
                    await Task.Delay(2000);
                    return Json(upload);
                }
                else
                {
                    return Json(new { error = "error" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { ex });
            }
        }

    }

    public class Uploader
    {
        public string? link { get; set; }
        public string? tempLink { get; set; }
        public string? thumbnail { get; set; }
        public string? ex { get; set; }
    }
}
