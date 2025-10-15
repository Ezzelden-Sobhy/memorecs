using Application.Service.Helpers;
using Application.Service.Interface;
using Application.ViewModels.Users;
using Data.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace IoC.Services.Middleware;

public sealed class QrPromptMiddleware
{
    private readonly RequestDelegate _next;

    public QrPromptMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(
        HttpContext ctx,
        ITempDataDictionaryFactory tempFactory,
        IDistributorService regService)
    {
        // don’t re-prompt on assets or ajax endpoints
        var path = ctx.Request.Path.Value ?? "";
        if (path.StartsWith("/api", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/_framework", StringComparison.OrdinalIgnoreCase) ||
            path.EndsWith(".css", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/account/login", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/account/register", StringComparison.OrdinalIgnoreCase) ||
            path.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
        {
            await _next(ctx);
            return;
        }

        
        
        var code = ctx.Request.Cookies["dc"];
        
        if (!string.IsNullOrWhiteSpace(code) &&
            !(ctx.User?.Identity?.IsAuthenticated ?? false))
        {
            // make sure the cookie survives (it does), then redirect to login once
            var returnUrl = ctx.Request.Path + ctx.Request.QueryString;
            ctx.Response.Redirect($"/en/Account/Login?returnUrl={Uri.EscapeDataString(returnUrl)}");
            return; // stop pipeline here
        }

        // prevent re-showing the modal in a loop
        var alreadyPrompted = ctx.Request.Cookies.ContainsKey("dc_prompted");

        if (!string.IsNullOrWhiteSpace(code) && !alreadyPrompted &&
            (ctx.User?.Identity?.IsAuthenticated ?? false))
        {
            
            var qrCodeType = HelperMethods.Decrypt<DistributorCustomerSettingVM>(code, Config.EncryptKey);
            if (qrCodeType != null)
            {
                var distributor = await regService.GetDistributorAsync(qrCodeType.Id);

                if (distributor != null)
                {
                    // Stash minimal info into TempData (serializable strings)
                    var temp = tempFactory.GetTempData(ctx);
                    temp["ShowQrConfirm"] = "1";
                    temp["QrDistributorId"] = distributor?.UserInfo?.FullName?.ToString();
                    temp["QrDistributorLogo"] = !string.IsNullOrWhiteSpace(distributor.Distributor.Logo) ?Config.ImageflowS3Key + distributor.Distributor.Logo : "";
                    temp["QrDistributorRef"] = qrCodeType.ReferenceNumber;
                    temp["QrDistributorPolicy"] = qrCodeType.Policy.ToString();
                    temp["QrDistributorLimit"] = qrCodeType.RecordLimit.ToString();
                    temp["QrDistributorTypes"] = string.Join(",", qrCodeType.RecordTypes);

                    // mark we’ve prompted (10 min)
                    ctx.Response.Cookies.Append("dc_prompted", "1", new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = ctx.Request.IsHttps,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.UtcNow.AddMinutes(10),
                        IsEssential = true,
                        Path = "/"
                    });
                }
                else
                {
                    // invalid/expired → clear cookie
                    ctx.Response.Cookies.Append("dc", "", new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = ctx.Request.IsHttps,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.UtcNow.AddMinutes(-1),
                        Path = "/"
                    });
                }
            }
        }

        await _next(ctx);
    }
}