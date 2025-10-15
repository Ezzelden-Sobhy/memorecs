using Amazon;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;

namespace Data.Service
{
    public static class Config
    {
        static Config()
        {
            UpdateProperties(Env);
        }

        public static SysEnvironment Env = SysEnvironment.Development;
        public static string NormalVoiceRecordJs { get; set; } = "/js/rec/voice_record_normal.js";
        public static string MinifyVoiceRecordJs { get; set; } = "/js/rec/voice_record_normal.js";

        public static string NormalRecordJs { get; set; } = "/js/rec/record_normal.js";
        public static string MinifyRecordJs { get; set; } = "/js/rec/record_normal.js";
        public static string LogoPath { get; set; } = "/images/logo.svg";
        public static string LogoPathSM { get; set; } = "/images/logo_sm.svg";
        public static string ProjectName { get; set; } = "Memorecs";
        public static string AWSAccessKey { get; set; } = "AKIARFII5AR3Q5N3L57E";
        public static string AWSSecretKey { get; set; } = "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";
        public static string AWSImagePath { get; set; } = "uploads/images/";
        public static string AWSFilePath { get; set; } = "uploads/files/";
        public static string AWSBucketAssets { get; set; } = "takenshot-assets";

        public static string AWSSNSARNAndroid { get; set; }
        public static string AWSSNSARNIOS { get; set; }

        public static string Placeholder { get; set; } = "images/front/placeholder.png";
        public static string AssetsDomain { get; set; }
        public static string ImageflowS3Key { get; set; } = "/assets/";
        public static string VideoBaseURLImg { get; set; } = "https://img.youtube.com/vi/";
        public static string Video { get; set; } = "https://www.youtube.com/embed/";
        public static string PictureBaseURL { get; set; }

        public static string BaseURL { get; set; } = "https://.com";
        public static string DeletionRequestURL { get; set; } = $"{BaseURL}/en/account/fb/deletion?code=";

        //paytabs
        public static string SuccessURL { get; set; } = "/Booking/PaymentDone/";
        public static string IPNDomain { get; set; }
        public static string PTPayUrl { get; set; }
        public static string PTCurrency { get; set; }

        public static string PayTabsProfileId { get; set; }
        public static string PayTabsServerKey { get; set; }
        public static string CallbackUrl { get; set; }

        public static string IpnKey { get; set; } = "a0faab2a-6feb-416e-88e8-48bb6855c100";
        public static string PTAddress { get; set; } = "address street";
        public static string PTState { get; set; } = "01";
        public static string PTZip { get; set; } = "12345";
        public static string PTCountry { get; set; } = "SA";
        public static string PTMobile { get; set; } = "0522222222";
        public static string PTIP { get; set; } = "1.1.1.1";

        public static string ReturnUrl { get; set; } = $"{SuccessURL}";
        public static string WebViewReturnUrl { get; set; } = $"/Booking/WebViewPaymentDone/";
        public static string WebViewReturnUrlParam { get; set; } = "&WebView=true";

        public static RegionEndpoint RegionEndpoint { get; set; } = RegionEndpoint.USEast2;

        public static string AdminUserId { get; set; } = "3c8a5aa9-1ff5-4f6a-a495-4c47a1f35790";
        public static string Domain { get; set; }
        public static string TicketMX_Domain { get; set; } = "ticketmx.com";
        public static string TicketMX_API { get; set; }
        public static string API { get; set; }
        public static string Website { get; set; }
        public static string RecordPath { get; set; } = "/en/voice/record/";
        public static string Schema { get; set; } = "https://";
        public static string JWTWebIssuer { get; set; }
        public static string JWTWebAudience { get; set; }
        public static string JWTWebKey { get; set; }
        public static string EncryptKey { get; set; } = "pLlZIOOJrK8miifiQ4MZqZIkHUZwp2ub";

        public static string AppleSandboxSubscriptionURL { get; set; } = "api.storekit-sandbox.itunes.apple.com";
        public static string AppleSandboxVerifyReceiptURL { get; set; } = "sandbox.itunes.apple.com";

        public static string AppleSubscriptionURL { get; set; } = "api.storekit.itunes.apple.com";
        public static string AppleVerifyReceiptURL { get; set; } = "buy.itunes.apple.com";

        public static string Write_DefaultConnection { get; set; }
        public static string Read_DefaultConnection { get; set; }

        public static string Environment { get; set; }
        public static int AbsoluteExpirationSecond { get; set; }
        public static int SlidingExpirationSecond { get; set; }

        public static int AbsoluteExpirationMinute { get; set; }
        public static int SlidingExpirationMinute { get; set; }
        public static int YearMin { get; set; }
        public static int MonthMin { get; set; }
        public const string UnifonicUrl = "test";
        public const string UserTrack = "UserTrack";
        public static int CacheDays { get; set; } = 1;

        public static string GenerateRegexPattern()
        {
            // 1. List all allowed domains in their escaped form
            var domains = new[]
            {
                "facebook\\.com",
                "twitter\\.com",
                "youtu\\.be",
                "(?:music\\.)?youtube\\.com",
                "instagram\\.com",
                "(?:(?:play|open)\\.)?spotify\\.com",
                "(?:(?:play|open)\\.)?anghami\\.com",
                "soundcloud\\.com"
            };

            // 2. Join them with |
            string domainPattern = string.Join("|", domains);

            // 3. Build the final regex pattern
            return $@"^(?:https?:\/\/(?:www\.)?)?(?:{domainPattern})\/.*$";
        }

        private static void UpdateProperties(SysEnvironment env)
        {
            switch (env)
            {
                case SysEnvironment.Production:
                    AssetsDomain = "https://d1zjesewe6o758.cloudfront.net";
                    Environment = "prod";
                    AWSSNSARNAndroid = "arn:aws:sns:eu-central-1::app/GCM/android";
                    AWSSNSARNIOS = "arn:aws:sns:eu-central-1::app/APNS/ios";
                    Domain = "memorecs.com";
                    TicketMX_API = $"https://api.{TicketMX_Domain}";
                    Website = $"https://{Domain}";
                    JWTWebIssuer = Website;
                    JWTWebAudience = Website;
                    JWTWebKey = "29453559b5dbaV61f4V9ac335f9e89d8d321";
                    API = $"https://api.{Domain}";
                    PictureBaseURL = $"{AssetsDomain}/";

                    IPNDomain = API;
                    CallbackUrl = $"booking/PayTabsCallback?key={IpnKey}";
                    PTPayUrl = "https://secure-egypt.paytabs.com";
                    PTCurrency = "EGP";
                    PayTabsProfileId = "77816";
                    PayTabsServerKey = "SWJNWRTWN6-J2GKD2DLG6-DMZMZK2DDH";
                    YearMin = 60;
                    MonthMin = 5;
                    BaseURL = $"https://{Website}";
                    DeletionRequestURL = $"{BaseURL}/en/account/fb/deletion?code=";

                    Write_DefaultConnection = "Server=3.132.231.113;Port=5432;Database=memorecs_prod;User Id=postgres;Password=evn8ZV5myJ!@";
                    Read_DefaultConnection = "Server=3.132.231.113;Port=5432;Database=memorecs_prod;User Id=postgres;Password=evn8ZV5myJ!@";

                    AbsoluteExpirationSecond = 30;
                    SlidingExpirationSecond = 30;
                    AbsoluteExpirationMinute = 60;
                    SlidingExpirationMinute = 60;
                    break;

                case SysEnvironment.Development:

                    AssetsDomain = "https://d1zjesewe6o758.cloudfront.net";
                    Environment = "dev";
                    AWSSNSARNAndroid = "arn:aws:sns:eu-central-1::app/GCM/android";
                    AWSSNSARNIOS = "arn:aws:sns:eu-central-1::app/APNS/ios";
                    Domain = "memorecs.com";
                    TicketMX_API = $"https://devapi.{TicketMX_Domain}";
                    Website = $"https://dev.{Domain}";
                    JWTWebIssuer = Website;
                    JWTWebAudience = Website;
                    JWTWebKey = "29453559b5dbaV61f4V9ac335f9e89d8d321";
                    API = $"https://api.{Domain}";
                    PictureBaseURL = $"{AssetsDomain}/";

                    IPNDomain = API;
                    CallbackUrl = $"booking/PayTabsCallback?key={IpnKey}";
                    PTPayUrl = "https://secure-egypt.paytabs.com";
                    PTCurrency = "EGP";
                    PayTabsProfileId = "77816";
                    PayTabsServerKey = "SWJNWRTWN6-J2GKD2DLG6-DMZMZK2DDH";
                    YearMin = 60;
                    MonthMin = 5;
                    BaseURL = $"https://{Website}";
                    DeletionRequestURL = $"{BaseURL}/en/account/fb/deletion?code=";

                    Write_DefaultConnection = "Server=3.132.231.113;Port=5432;Database=memorecs;User Id=postgres;Password=evn8ZV5myJ!@";
                    Read_DefaultConnection = "Server=3.132.231.113;Port=5432;Database=memorecs;User Id=postgres;Password=evn8ZV5myJ!@";

                    AbsoluteExpirationSecond = 30;
                    SlidingExpirationSecond = 30;

                    AbsoluteExpirationMinute = 60;
                    SlidingExpirationMinute = 60;

                    break;

                case SysEnvironment.Test:

                    AssetsDomain = "https://d1zjesewe6o758.cloudfront.net";
                    Environment = "dev";
                    AWSSNSARNAndroid = "arn:aws:sns:eu-central-1::app/GCM/android";
                    AWSSNSARNIOS = "arn:aws:sns:eu-central-1::app/APNS/ios";
                    Domain = "memorecs.com";
                    TicketMX_API = $"https://devapi.{TicketMX_Domain}";
                    Website = $"https://dev.{Domain}";
                    JWTWebIssuer = Website;
                    JWTWebAudience = Website;
                    JWTWebKey = "29453559b5dbaV61f4V9ac335f9e89d8d321";
                    API = $"https://api.{Domain}";
                    PictureBaseURL = $"{AssetsDomain}/";

                    IPNDomain = API;
                    CallbackUrl = $"booking/PayTabsCallback?key={IpnKey}";
                    PTPayUrl = "https://secure-egypt.paytabs.com";
                    PTCurrency = "EGP";
                    PayTabsProfileId = "77816";
                    PayTabsServerKey = "SWJNWRTWN6-J2GKD2DLG6-DMZMZK2DDH";
                    YearMin = 60;
                    MonthMin = 5;
                    BaseURL = $"https://{Website}";
                    DeletionRequestURL = $"{BaseURL}/en/account/fb/deletion?code=";

                    Write_DefaultConnection = "Server=3.132.231.113;Port=5432;Database=memorecs_test;User Id=postgres;Password=evn8ZV5myJ!@";
                    Read_DefaultConnection = "Server=3.132.231.113;Port=5432;Database=memorecs_test;User Id=postgres;Password=evn8ZV5myJ!@";

                    AbsoluteExpirationSecond = 30;
                    SlidingExpirationSecond = 30;

                    AbsoluteExpirationMinute = 60;
                    SlidingExpirationMinute = 60;

                    break;

                case SysEnvironment.Local:

                    AssetsDomain = "https://d1zjesewe6o758.cloudfront.net";
                    Environment = "dev";
                    AWSSNSARNAndroid = "arn:aws:sns:eu-central-1::app/GCM/android";
                    AWSSNSARNIOS = "arn:aws:sns:eu-central-1::app/APNS/ios";
                    Domain = "memorecs.com";
                    TicketMX_API = $"https://devapi.{TicketMX_Domain}";
                    Website = $"https://dev.{Domain}";
                    JWTWebIssuer = Website;
                    JWTWebAudience = Website;
                    JWTWebKey = "29453559b5dbaV61f4V9ac335f9e89d8d321";
                    API = $"https://api.{Domain}";
                    PictureBaseURL = $"{AssetsDomain}/";

                    IPNDomain = API;
                    CallbackUrl = $"booking/PayTabsCallback?key={IpnKey}";
                    PTPayUrl = "https://secure-egypt.paytabs.com";
                    PTCurrency = "EGP";
                    PayTabsProfileId = "77816";
                    PayTabsServerKey = "SWJNWRTWN6-J2GKD2DLG6-DMZMZK2DDH";
                    YearMin = 60;
                    MonthMin = 5;
                    BaseURL = $"https://{Website}";
                    DeletionRequestURL = $"{BaseURL}/en/account/fb/deletion?code=";
                    Write_DefaultConnection = "Server=localhost;Port=5432;Database=memorecs_local;User Id=postgres;Password=secret";
                    Read_DefaultConnection = "Server=localhost;Port=5432;Database=memorecs_local;User Id=postgres;Password=secret";
                    AbsoluteExpirationSecond = 30;
                    SlidingExpirationSecond = 30;

                    AbsoluteExpirationMinute = 60;
                    SlidingExpirationMinute = 60;
                    break;
            }
        }


        public static List<string> HiddenUsers()
        {
            return new List<string>() { "494b2239-5bd6-45e0-a2e4-b1b36ffb18ef", "74e5ca29-0135-4d98-8160-2a51394c8cec", "1b2d7150-805c-4863-885d-eb19093979e4", "fa4973c0-54a9-4322-9f01-b19ea83cd530" };
        }



        public static MemoryCacheEntryOptions GetCacheEntryOptionMinute()
        {
            return new MemoryCacheEntryOptions
            {
                // AbsoluteExpiration = DateTime.Now.AddMinutes(AbsoluteExpirationMinute),
                // SlidingExpiration = TimeSpan.FromMinutes(SlidingExpirationMinute),
                //
                AbsoluteExpiration = DateTime.Now.AddMinutes(5),
                SlidingExpiration = TimeSpan.FromMinutes(5),
                Size = 1024,
            };
        }
        
        public static MemoryCacheEntryOptions GetCacheEntryOptionDays(int days)
        {
            return new MemoryCacheEntryOptions
            {
       
                AbsoluteExpiration = DateTime.Now.AddDays(days),
                SlidingExpiration = TimeSpan.FromDays(days),
                Size = 1024,
            };
        }




        public static string? GetIpAddress(IHttpContextAccessor _httpContextAccessor)
        {
            var ipAddress = string.IsNullOrEmpty(_httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString()) ? "0:0:0:1" :
                _httpContextAccessor.HttpContext.Connection?.RemoteIpAddress?.ToString();
            return ipAddress;
        }

        public static string? GetUserId(IHttpContextAccessor _httpContextAccessor, UserManager<ApplicationUser> _userManager)
        {
            var updatedByUserId = _httpContextAccessor?.HttpContext?.User != null ? _userManager.GetUserId(_httpContextAccessor?.HttpContext?.User) ??
                                                                                    AdminUserId : AdminUserId;
            return updatedByUserId;
        }

    }
    public class ImageResponse
    {
        public bool IsSuccess { get; set; }
        public string? Link { get; set; }
        public string? FileName { get; set; }
        public List<string>? Message { get; set; }
    }
}
