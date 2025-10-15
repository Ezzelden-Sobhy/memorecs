using System.Reflection;
using System.Text.Json.Serialization;
using System.Web;
using Data.Service;
using Imageflow.Fluent;
using Imageflow.Server;
using IoC;
using IoC.Services.Filters;
using IoC.Services.Middleware;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.Extensions.FileProviders;
using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddRazorPages()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    })
    .AddRazorRuntimeCompilation()
    .AddSessionStateTempDataProvider()
    .AddCookieTempDataProvider()
    .AddXmlSerializerFormatters()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix,
        opts => { opts.ResourcesPath = "Resources"; })
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
        {
            var assemblyName = new AssemblyName(typeof(SharedResource).GetTypeInfo().Assembly.FullName);
            return factory.Create("SharedResource", assemblyName.Name);
        };
    });

builder.Services.AddControllersWithViews(option => { option.EnableEndpointRouting = false; })
    .AddRazorRuntimeCompilation()
    .AddSessionStateTempDataProvider()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    })
    .AddCookieTempDataProvider()
    .AddXmlSerializerFormatters()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix,
        opts => { opts.ResourcesPath = "Resources"; })
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
        {
            var assemblyName = new AssemblyName(typeof(SharedResource).GetTypeInfo().Assembly.FullName);
            return factory.Create("SharedResource", assemblyName.Name);
        };
    });

DependencyContainer.RegisterServices(builder.Services, builder.Environment, builder.Configuration);


builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = false;
    options.ExpireTimeSpan = TimeSpan.FromDays(3);
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
    options.SlidingExpiration = true;
    options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
    options.Events = new CookieAuthenticationEvents()
    {
        OnRedirectToLogin = async (ctx) => {
            if (ctx.Request.Path.StartsWithSegments(new PathString("/en")))
            {
                ctx.Response.Redirect("/en/account/login?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.Path.ToString()));
            }
            else if (ctx.Request.Path.StartsWithSegments(new PathString("/ar")))
                ctx.Response.Redirect("/ar/account/login?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.Path.ToString()));
            else
                ctx.Response.Redirect("/en/account/login?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.Path.ToString()));

        },
        OnRedirectToAccessDenied = async (ctx) => {
            if (ctx.Request.Path.StartsWithSegments(new PathString("/en")))
            {
                ctx.Response.Redirect("/en/account/login?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.Path.ToString()));

            }
            else if (ctx.Request.Path.StartsWithSegments(new PathString("/ar")))
                ctx.Response.Redirect("/ar/account/login?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.Path.ToString()));
            else 
                ctx.Response.Redirect("/en/account/login?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.Path.ToString()));
        }
    };
});
builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap.Add("language", typeof(LanguageRouteConstraint));
});

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


DependencyContainer.RegisterConfigure(app, builder.Environment);


app.UseImageflow(new ImageflowMiddlewareOptions()
    .SetMapWebRoot(true)
    .SetAllowDiskCaching(true)
    .SetAllowCaching(true)
    .SetDefaultCacheControlString("public, max-age=2592000")
    .AddCommandDefault("down.filter", "mitchell")
    .AddCommandDefault("f.sharpen", "15")
    .AddCommandDefault("webp.quality", "100")
    .AddCommandDefault("jpg.quality", "100")
    .AddCommandDefault("jpeg.quality", "100")
    .AddCommandDefault("png.quality", "100")
    .AddCommandDefault("ignore_icc_errors", "true")
    .SetUsePresetsExclusively(false)
    .AddPreset(new PresetOptions("large", PresetPriority.DefaultValues)
        .SetCommand("width", "1024")
        .SetCommand("height", "1024")
        .SetCommand("mode", "max"))
    .SetJobSecurityOptions(new SecurityOptions()
        .SetMaxDecodeSize(new FrameSizeLimit(100000, 100000, 1000))
        .SetMaxFrameSize(new FrameSizeLimit(100000, 100000, 1000))
        .SetMaxEncodeSize(new FrameSizeLimit(100000, 100000, 1000)))
);
app.UseFileServer();
app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        const int durationInSeconds = 60 * 60 * 24 * 7;
        ctx.Context.Response.Headers[HeaderNames.CacheControl] =
            "public,max-age=" + durationInSeconds;
    }
});

if (!builder.Environment.IsDevelopment())
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), @".well-known")),
        RequestPath = new PathString("/.well-known"),
        ServeUnknownFileTypes = true // serve extensionless file
    });
}

if (builder.Environment.IsDevelopment())
{
    //app.UseMiddleware<ImagePathMiddleware>(Config.Website);
}


app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<QrPromptMiddleware>();

app.UseMvc(routes =>
{
    routes.MapRoute(
        name: "RecordToken",
        template: "{language}/Record/{action}/{token?}",
        defaults: new { controller = "Record", action = "Index" },
        constraints: new
        {
            language = new RegexRouteConstraint("^[a-z]{2}(?:-[A-Z]{2})?$")
        });

    
    routes.MapRoute(
        name: "AddQrCode",
        template: "{language}/Profile/AddQrCode/{token}",
        defaults: new { controller = "Profile", action = "AddQrCode" },
        constraints: new
        {
            language = new RegexRouteConstraint("^[a-z]{2}(?:-[A-Z]{2})?$")
        });

    
    routes.MapRoute(
        name: "VoiceToken",
        template: "{language}/{controller}/Record/{token?}",
        defaults: new { controller = "Voice", action = "Record" },
        constraints: new
        {
            language = new RegexRouteConstraint("^[a-z]{2}(?:-[A-Z]{2})?$")
        });


    routes.MapRoute(
        name: "Default",
        template: "{language}/{controller}/{action}/{id?}",
        defaults: new { controller = "Home", action = "Index" },
        constraints: new
        {
            language = new RegexRouteConstraint("^[a-z]{2}(?:-[A-Z]{2})?$")
        });

    routes.MapRoute("HomePage", "{*url}", defaults: new { controller = "Home", action = "Redirect" });
    routes.MapRoute("Redirect", "", new { controller = "Home", action = "Redirect" });
});

app.Run();