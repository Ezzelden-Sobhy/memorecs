using System.Text;
using Microsoft.AspNetCore.Http;

namespace IoC.Services.Middleware;

public class ImagePathMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _domain;

    public ImagePathMiddleware(RequestDelegate next, string domain)
    {
        _next = next;
        _domain = domain;
    }

    public async Task Invoke(HttpContext context)
    {
        // Intercept the response
        var originalBodyStream = context.Response.Body;
        using (var responseBody = new MemoryStream())
        {
            context.Response.Body = responseBody;

            // Continue processing the request
            await _next(context);

            // Modify the HTML response if Content-Type is text/html
            if (context.Response.ContentType?.ToLower().Contains("text/html") == true)
            {
                responseBody.Seek(0, SeekOrigin.Begin);
                var htmlContent = await new StreamReader(responseBody).ReadToEndAsync();
                var modifiedHtmlContent = ModifyImagePath(htmlContent);
                var modifiedHtmlBytes = Encoding.UTF8.GetBytes(modifiedHtmlContent);
                await originalBodyStream.WriteAsync(modifiedHtmlBytes, 0, modifiedHtmlBytes.Length);
            }
            else
            {
                // Pass through for non-HTML responses
                responseBody.Seek(0, SeekOrigin.Begin);
                await responseBody.CopyToAsync(originalBodyStream);
            }
        }
    }

    private string ModifyImagePath(string htmlContent)
    {
        // Modify image paths in the HTML content
        // Replace src="/ with src="https://yourdomain.com/
        return htmlContent.Replace("src=\"/", $"src=\"{_domain}/");
    }
}