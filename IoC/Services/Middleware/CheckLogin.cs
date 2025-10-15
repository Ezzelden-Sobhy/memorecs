using Data.Context;
using Data.Service;
using Domain.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;


namespace IoC.Services.Middleware;

public class CheckLogin
{
    private readonly RequestDelegate _next;
    public CheckLogin(RequestDelegate next)
    {
        _next = next;

    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        var _read = httpContext.RequestServices.GetRequiredService<ReadDBContext>();
        var _signInManager = httpContext.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>();

        var islogin = httpContext.User.Identity.IsAuthenticated;
        var path = httpContext.Request.Path;

        if (islogin && (path == null || path.Value.ToLower().Contains("/account/logout") || path.Value.ToLower().Contains("/admin/account/logout")))
        {
            httpContext.Session.Clear();
            await _signInManager.SignOutAsync();
            await httpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            httpContext.Response.Redirect($"/Account/login");

        }
        if (islogin)
        {
            var confirmClaims = httpContext.User?.Claims.FirstOrDefault(e => e.Type == ClaimTypes.NameIdentifier)?.Value;
            var currrentUser = await _read.Users.Where(e => e.Id == confirmClaims && e.Active).FirstOrDefaultAsync();
            if (currrentUser != null)
            {
                await _read.Entry(currrentUser).ReloadAsync();
                var sessionId = httpContext.Session.GetString(Config.UserTrack);
                if (sessionId == null)
                {
                    httpContext.Session.Clear();
                    await _signInManager.SignOutAsync();
                    await httpContext.SignOutAsync(IdentityConstants.ExternalScheme);
                    httpContext.Response.Redirect($"/Account/login");

                }
                var loginTrack = await _read.LoginTracks.Where(e => e.UserId == currrentUser.Id && e.SessionId == sessionId && !e.IsLogged).FirstOrDefaultAsync();
                if (loginTrack != null && !loginTrack.IsLogged)
                {
                    httpContext.Session.Clear();
                    await _signInManager.SignOutAsync();
                    await httpContext.SignOutAsync(IdentityConstants.ExternalScheme);
                    httpContext.Response.Redirect($"/Account/login");

                }
            }
            else
            {
                httpContext.Session.Clear();
                await _signInManager.SignOutAsync();
                await httpContext.SignOutAsync(IdentityConstants.ExternalScheme);
                httpContext.Response.Redirect($"/Account/login");
            }
        }


        await _next(httpContext);
    }
}

// Extension method used to add the middleware to the HTTP request pipeline.
public static class CheckLoginExtensions
{
    public static IApplicationBuilder UseCheckLogin(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CheckLogin>();
    }
}
