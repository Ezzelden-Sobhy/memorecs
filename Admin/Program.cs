using Imageflow.Fluent;
using Imageflow.Server;
using IoC;
using IoC.Services.Middleware;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.FileProviders;
using Microsoft.Net.Http.Headers;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages()
    .AddSessionStateTempDataProvider()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    })
    .AddCookieTempDataProvider()
    .AddXmlSerializerFormatters()
    .AddRazorRuntimeCompilation()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix,
        opts => { opts.ResourcesPath = ""; })
    .AddDataAnnotationsLocalization(options =>
    {
        //    options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource));
        options.DataAnnotationLocalizerProvider = (type, factory) =>
        {
            var assemblyName = new AssemblyName(typeof(SharedResource).GetTypeInfo().Assembly.FullName);
            return factory.Create("SharedResource", assemblyName.Name);
        };

    });

builder.Services.AddControllersWithViews()
    .AddSessionStateTempDataProvider()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    })
    .AddCookieTempDataProvider();

DependencyContainer.RegisterServices(builder.Services, builder.Environment, builder.Configuration);
builder.Services.Configure<CookieTempDataProviderOptions>(options =>
{
    options.Cookie.IsEssential = true;
});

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
        OnRedirectToLogin = async (ctx) =>
        {
            ctx.Response.Redirect("/account/login?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.Path.ToString()));

        },
        OnRedirectToAccessDenied = async (ctx) =>
        {
            ctx.Response.Redirect("/account/login?returnUrl=" + HttpUtility.UrlEncode(ctx.Request.Path.ToString()));
        }

    };

});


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
        ServeUnknownFileTypes = true// serve extensionless file
    });
}


app.UseRouting();

app.UseAuthentication();
app.UseCheckLogin();
app.UseAuthorization();
app.UseMiddleware<GlobalAuthorizationMiddleware>();

app.MapControllerRoute(
    name: "WarehouseProductGenerateQRCodeRequests",
    pattern: "WarehouseProductGenerateQRCodeRequests/{action}/{WarehouseId}/{WarehouseItemId}/{id?}",
    defaults: new { controller = "WarehouseProductGenerateQRCodeRequests", action = "Index" });

app.MapControllerRoute(
    name: "MaterialItemSubjects",
    pattern: "MaterialItemSubjects/{action}/{materialItemId}/{id?}",
    defaults: new { controller = "MaterialItemSubjects", action = "Index" });

app.MapControllerRoute(
    name: "WarehouseItems",
    pattern: "WarehouseItems/{action}/{WarehouseId}/{id?}",
    defaults: new { controller = "WarehouseItems", action = "Index" });

app.MapControllerRoute(
    name: "ProductPrices",
    pattern: "ProductPrices/{action}/{productId}/{id?}",
    defaults: new { controller = "ProductPrices", action = "Index" });

app.MapControllerRoute(
    name: "Records",
    pattern: "Records/{action}/{invoiceId}/{invoiceItemId}/{id?}",
    defaults: new { controller = "Records", action = "Index" });

app.MapControllerRoute(
    name: "Groups",
    pattern: "Groups/{action}/{partnerId}/{id?}",
    defaults: new { controller = "Groups", action = "Index" });

app.MapControllerRoute(
    name: "InvoiceTransactions",
    pattern: "InvoiceTransactions/{action}/{invoiceId}/{id?}",
    defaults: new { controller = "InvoiceTransactions", action = "Index" });

app.MapControllerRoute(
    name: "Cities",
    pattern: "Cities/{action}/{countryId}/{id?}",
    defaults: new { controller = "Cities", action = "Index" });
app.MapControllerRoute(
    name: "Blocks",
    pattern: "Blocks/{action}/{blockType}/{id?}",
    defaults: new { controller = "Blocks", action = "Index" });

app.MapControllerRoute(
    name: "Cities",
    pattern: "Cities/{action}/{countryId}/{id?}",
    defaults: new { controller = "Cities", action = "Index" });


app.MapControllerRoute(
    name: "ProductSettings",
    pattern: "ProductSettings/{action}/{productId}",
    defaults: new { controller = "ProductSettings", action = "Index" });

app.MapControllerRoute(
    name: "WarehouseTransactions",
    pattern: "WarehouseTransactions/{action}/{WarehouseId}/{id?}",
    defaults: new { controller = "WarehouseTransactions", action = "Index" });

app.MapControllerRoute(
    name: "ManageStakeholders",
    pattern: "ManageStakeholders/{action}/{stakeHolderId?}/{id?}",
    defaults: new { controller = "ManageStakeholders", action = "Index" });

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller}/{action}/{id?}",
    defaults: new { controller = "Home", action = "Index" });


app.Run();