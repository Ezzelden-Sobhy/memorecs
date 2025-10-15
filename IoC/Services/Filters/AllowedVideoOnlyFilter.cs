
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace IoC.Services.Filters;

public sealed class AllowedVideoOnlyFilter : ActionFilterAttribute
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp4", ".webm", ".mov", ".mkv", ".avi", ".wmv", ".m4v", ".mpeg", ".mpg", ".3gp", ".ts"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "video/mp4", "video/webm", "video/quicktime", "video/x-matroska",
        "video/x-msvideo", "video/x-ms-wmv", "video/x-m4v",
        "video/mpeg", "video/3gpp", "video/mp2t"
    };

    private readonly long _maxBytes;

    /// <param name="maxBytes">Max size in bytes (default 10 MB)</param>
    public AllowedVideoOnlyFilter(long maxBytes = 10 * 1024 * 1024)
        => _maxBytes = maxBytes;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var req = context.HttpContext.Request;

        if (!req.HasFormContentType)
        {
            context.Result = new BadRequestObjectResult("Expected multipart/form-data.");
            return;
        }

        var files = req.Form.Files;
        if (files.Count == 0)
        {
            context.Result = new BadRequestObjectResult("No file uploaded.");
            return;
        }

        foreach (var file in files)
        {
            var ext = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(ext))
            {
                context.Result = new BadRequestObjectResult($"Only video files are allowed. Invalid extension: {ext}");
                return;
            }

            if (file.Length <= 0 || file.Length > _maxBytes)
            {
                context.Result = new BadRequestObjectResult(
                    $"Video size must be > 0 and ≤ {_maxBytes / (1024 * 1024)} MB.");
                return;
            }

            // Accept any video/*, but also explicitly allow common vendor types above
            var ct = file.ContentType ?? "";
            if (!ct.StartsWith("video/", StringComparison.OrdinalIgnoreCase) &&
                !AllowedContentTypes.Contains(ct))
            {
                context.Result = new BadRequestObjectResult($"Invalid Content-Type for video: {ct}");
                return;
            }
        }
    }
}