using Amazon.Extensions.NETCore.Setup;
using Amazon.Runtime;
using Amazon.S3;
using Application.AutoMapper;
using Data.Context;
using Data.Service;
using DataTables.AspNet.AspNetCore;
using Domain.Models;
using Hangfire;
using Hangfire.PostgreSql;
using Imageflow.Server.DiskCache;
using Imageflow.Server.Storage.S3;
using IoC.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using reCAPTCHA.AspNetCore;
using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using Imageflow.Server.HybridCache;
using UoN.ExpressiveAnnotations.NetCore.DependencyInjection;

namespace IoC
{
    public class DependencyContainer
    {
        public IConfiguration Configuration { get; }
        public DependencyContainer(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        public static void RegisterServices(IServiceCollection services, IWebHostEnvironment Env, IConfiguration configuration)
        {
            //cache
            // services.AddUnifiedCaching()
            //         .UseInMemoryCache()
            //         .SetSlidingExpiration(1)
            //         .SetAbsoluteExpiration(1);

            services.AddLocalization(options => options.ResourcesPath = "Resources");


            //MediatR
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            services.AddDbContext<WriteDbContext>(options => options.UseNpgsql(Config.Write_DefaultConnection,
            npgsqlOptionsAction: sqlOptions => { sqlOptions.EnableRetryOnFailure(); }));

            services.AddDbContext<ReadDBContext>(options => options.UseNpgsql(Config.Read_DefaultConnection,
            npgsqlOptionsAction: sqlOptions => { sqlOptions.EnableRetryOnFailure(); }));


            //hangfire setting
            // Add Hangfire services.
            // services.AddHangfire(e =>
            //     e.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            //     .UseSimpleAssemblyNameTypeSerializer()
            //     .UseRecommendedSerializerSettings()
            //     .UsePostgreSqlStorage(options =>
            //     {
            //         options.UseNpgsqlConnection(Config.Write_DefaultConnection);
            //     })
            // );
            //
            // services.AddHangfireServer();
            if (Env.IsDevelopment())
            {
                services.AddDatabaseDeveloperPageExceptionFilter();
            }

            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            services.AddExpressiveAnnotations();

            //AutoMapper

            services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);
            services.Configure<BrotliCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);
            services.AddResponseCompression(options =>
            {
                options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[] { "application/octet-stream" });
                options.Providers.Add<BrotliCompressionProvider>();
                options.Providers.Add<GzipCompressionProvider>();
                options.EnableForHttps = true;
            });
            
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.HttpOnly = HttpOnlyPolicy.Always;
                options.Secure = CookieSecurePolicy.Always;
                options.MinimumSameSitePolicy = SameSiteMode.Lax;

            });
            services.AddCors();

            services.Configure<RecaptchaSettings>(configuration.GetSection("RecaptchaSettings"));
            services.AddTransient<IRecaptchaService, RecaptchaService>();


            services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            })
                .AddCookie(cfg =>
                {
                    cfg.SlidingExpiration = true;
                    cfg.Cookie.SameSite = SameSiteMode.None;
                })
                .AddJwtBearer(cfg =>
                {
                    cfg.RequireHttpsMetadata = false;
                    cfg.SaveToken = true;
                    cfg.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidIssuer = Config.JWTWebIssuer,
                        ValidAudience = Config.JWTWebAudience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Config.JWTWebKey)),
                        ValidateAudience = true,
                        ValidateIssuer = true,
                        ValidateIssuerSigningKey = true,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });


            RegisterModelsServices.RegisterModelServices(services);


            services.RegisterDataTables();
            services.AddHttpClient();

            services.AddHttpContextAccessor();
            // Configure supported cultures and localization options
            services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new[]
                {
                    new CultureInfo("ar-EG"),
                    new CultureInfo("ar"),
                    new CultureInfo("en-GB"),
                };
                var cultureProviders = new List<IRequestCultureProvider>
                {
                    new QueryStringRequestCultureProvider()
                };
                options.DefaultRequestCulture = new RequestCulture("en-GB", "en-GB");

                options.SupportedCultures = supportedCultures;

                options.SupportedUICultures = supportedCultures;

                options.RequestCultureProviders = cultureProviders;

                options.RequestCultureProviders.Insert(0, new RouteCultureProvider(options.DefaultRequestCulture));
            });


            services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                // options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789+" ;
                // Password settings
                options.Password.RequireDigit = false;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequiredUniqueChars = 0;

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // Signin settings
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedPhoneNumber = false;

                //// User settings
                options.User.RequireUniqueEmail = false;
                options.User.AllowedUserNameCharacters = null;

            })
                .AddEntityFrameworkStores<WriteDbContext>()
                .AddErrorDescriber<LocalizedIdentityErrorDescriber>()
                .AddDefaultTokenProviders();

            services.Configure<AuthMessageSenderOptions>(configuration);
            services.AddDistributedMemoryCache();

            services.AddSession(options =>
            {

                options.Cookie.IsEssential = true;
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

            });
            services.AddAutoMapper(typeof(AutoMapperConfiguration));

            AutoMapperConfiguration.RegisterMapping();

            services.AddCors();
            services.AddAWSService<IAmazonS3>(new AWSOptions
            {
                Credentials = new AnonymousAWSCredentials(),
                Region = Config.RegionEndpoint
            });
            if (Env.IsDevelopment())
            {

                services.AddImageflowS3Service(new S3ServiceOptions()
                    .MapPrefix(prefix: Config.ImageflowS3Key, s3Client: new AmazonS3Client(Config.AWSAccessKey, Config.AWSSecretKey, Config.RegionEndpoint), bucket: Config.AWSBucketAssets, "", false, false)
                );
            }
            else
            {
                services.AddImageflowS3Service(new S3ServiceOptions()
                    .MapPrefix(prefix: Config.ImageflowS3Key, s3Client: new AmazonS3Client(Config.RegionEndpoint), bucket: Config.AWSBucketAssets, "", false, false)
                );
            }
            
            

            services.AddImageflowHybridCache(
                new HybridCacheOptions(Path.Combine(Env.ContentRootPath, "wwwroot", "is_cache"))
                {
                    // How long after a file is created before it can be deleted
                    MinAgeToDelete = TimeSpan.FromDays(1),
                    
                    // How much RAM to use for the write queue before switching to synchronous writes
                    QueueSizeLimitInBytes = 100 * 1000 * 1000,
                    // The maximum size of the cache (1GB)
                    CacheSizeLimitInBytes = 1024 * 1024 * 1024,
                });          
            
            services.Configure<CookieTempDataProviderOptions>(options =>
            {
                options.Cookie.IsEssential = true;
            });
        }
        public static void RegisterConfigure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseResponseCompression();
            app.UseHttpsRedirection();

            app.UseSession();

            //use hangfire
            //app.UseHangfireServer();

            var localizationOptions = app.ApplicationServices.GetService<IOptions<RequestLocalizationOptions>>();
            app.UseRequestLocalization(localizationOptions.Value);

            app.UseCors(options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

            app.UseCookiePolicy();

        }

    }
}
