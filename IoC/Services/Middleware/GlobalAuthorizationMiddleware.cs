using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IoC.Services.Middleware;

public class GlobalAuthorizationMiddleware {
    private readonly RequestDelegate _next;

    public GlobalAuthorizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check if the endpoint has metadata (e.g., MVC Controller/Action)
        var endpoint = context.GetEndpoint();
        if (endpoint != null)
        {
            var isAllowAnonymous = endpoint.Metadata.GetMetadata<IAllowAnonymous>();

            // If the AllowAnonymous attribute is not set, check for authorization
            if (isAllowAnonymous == null)
            {
                var user = context.User;
                var language = context.GetRouteData().Values["language"]?.ToString();

                if (user.Identity is { IsAuthenticated: false })
                {
                    context.Response.Redirect($"{language}/Account/Login");
                    return;
                }

                var requiredRoles = endpoint.Metadata.GetMetadata<RequiredRoles>();
                if (requiredRoles != null && !requiredRoles.Roles.Any(role => user.IsInRole(role)))
                {
                    context.Response.Redirect($"{language}/Account/Login");

                    return;
                }
            }
        }

        await _next(context);
    }
}

public class RequiredRoles : Attribute {
    public string[] Roles { get; }

    public RequiredRoles(params string[] roles)
    {
        Roles = roles ?? Array.Empty<string>();
    }
}
