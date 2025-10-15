using Amazon.S3;
using Amazon.S3.Model;
using Data.Service;
using Domain.Models;
using Jose;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Application.ViewModels;
using Domain.Models.Constants;
using SkiaSharp;
using QRCoder;

namespace Application.Service.Helpers;

public static class HelperMethods
{

    public static string? ToRecordToken(this string? recordLink)
    {
        if (recordLink == null)
        {
            return null;
        }
        return  Convert.ToBase64String(Encoding.UTF8.GetBytes(recordLink))
            .TrimEnd('=').Replace('+', '-')
            .Replace('/', '_');
        
    }
    public static string? ToQrCode(this string ticketNumber, int? size = 5)
    {
        try
        {
            using (MemoryStream sm = new MemoryStream())
            {
                QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
                QRCodeData qRCodeData = qRCodeGenerator.CreateQrCode(ticketNumber, QRCodeGenerator.ECCLevel.Q);
                var qrCode = new  SvgQRCode(qRCodeData);
                return qrCode.GetGraphic(size ?? 5);
            }

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        return null;
    }
    
    public static string Encrypt(object data, string key)
    {
        var json = JsonConvert.SerializeObject(data);
        var keyBytes = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32)); // AES-256 key

        using var aes = Aes.Create();
        aes.Key = keyBytes;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream();
        ms.Write(aes.IV, 0, aes.IV.Length); // prepend IV

        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
        using (var sw = new StreamWriter(cs))
        {
            sw.Write(json);
        }

        return Convert.ToBase64String(ms.ToArray());
    }

    public static T Decrypt<T>(string cipherText, string key)
    {
        var fullCipher = Convert.FromBase64String(cipherText);
        var keyBytes = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));

        using var aes = Aes.Create();
        aes.Key = keyBytes;

        var iv = new byte[aes.BlockSize / 8];
        Array.Copy(fullCipher, iv, iv.Length);
        aes.IV = iv;

        var cipher = new byte[fullCipher.Length - iv.Length];
        Array.Copy(fullCipher, iv.Length, cipher, 0, cipher.Length);

        using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream(cipher);
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var sr = new StreamReader(cs);

        var json = sr.ReadToEnd();
        return JsonConvert.DeserializeObject<T>(json)!;
    }
   

    private static SKBitmap RenderSvgToBitmap(string svgText)
    {
        try
        {
            var svg = new SKSvg();
            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(svgText)))
            {
                var picture = svg.Load(stream);
                if (picture != null)
                {
                    var bitmap = new SKBitmap((int)picture.CullRect.Width, (int)picture.CullRect.Height);
                    using (var canvas = new SKCanvas(bitmap))
                    {
                        canvas.DrawPicture(picture);
                    }
                    return bitmap;
                }
                else
                {
                    // Handle the case where picture is null
                    // Perhaps log an error or return a default bitmap
                    return null;
                }
            }
        }
        catch (Exception ex)
        {
            // Handle exceptions
            Console.WriteLine("An error occurred: " + ex.Message);
            return null;
        }
    }
    public static byte[] GenerateQRCodeImage(string text, string invoiceNumber)
    {
        using (var qrGenerator = new QRCodeGenerator())
        {
            var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            var svgQrCode = new SvgQRCode(qrCodeData);
            var svgText = svgQrCode.GetGraphic(20);

            // Convert SVG to Bitmap using SkiaSharp
            var svgBitmap = RenderSvgToBitmap(svgText);

            // Create final bitmap with text
            int width = svgBitmap.Width;
            int height = svgBitmap.Height + 40; // Adjust height to accommodate text

            using (var finalBitmap = new SKBitmap(width, height))
            using (var canvas = new SKCanvas(finalBitmap))
            {
                // Draw QR code
                canvas.Clear(SKColors.White);
                canvas.DrawBitmap(svgBitmap, 0, 0);

                // Draw text
                var paint = new SKPaint
                {
                    Color = SKColors.Black,
                    TextSize = 90,
                    IsAntialias = true,
                    TextAlign = SKTextAlign.Center
                };
                canvas.DrawText(invoiceNumber, width / 2, svgBitmap.Height + 30, paint);

                // Encode the image
                using (var image = SKImage.FromBitmap(finalBitmap))
                using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                {
                    return data.ToArray();
                }
            }
        }
    }
    public static void AddModelStateError(ModelStateDictionary ModelState, IEnumerable<ErrorRequestViewModel> Errors)
    {
        foreach (var error in Errors)
            ModelState.AddModelError(error.Code, error.Description);
    }

    public static List<string> HiddenUsers()
    {
        return new List<string>() { "494b2239-5bd6-45e0-a2e4-b1b36ffb18ef", "74e5ca29-0135-4d98-8160-2a51394c8cec", "1b2d7150-805c-4863-885d-eb19093979e4", "fa4973c0-54a9-4322-9f01-b19ea83cd530" };
    }

    public static (List<string> ItemStatusList,string SelectedItem) GetInvoiceItemStatusByInvoiceStatus(InvoiceStatus invoiceStatus)
    {
        List<string> invoiceItemsStatus = new();
        string itemsStatusSelectedVal = string.Empty;

        switch (invoiceStatus)
        {

            case InvoiceStatus.ReturnPartiallyAccepted:
                invoiceItemsStatus = Enum.GetNames(typeof(InvoiceItemStatus))
                    .Where(c =>
                        c == nameof(InvoiceItemStatus.Accepted) || c == nameof(InvoiceItemStatus.Returned))
                    .ToList();
                itemsStatusSelectedVal = nameof(InvoiceItemStatus.Accepted);

                break;
            case InvoiceStatus.ReturnPartiallyDamaged:
                invoiceItemsStatus = Enum.GetNames(typeof(InvoiceItemStatus))
                    .Where(c =>
                        c == nameof(InvoiceItemStatus.Damaged) || c == nameof(InvoiceItemStatus.Returned))
                    .ToList();
                itemsStatusSelectedVal = nameof(InvoiceItemStatus.Damaged);
    
                break;
            case InvoiceStatus.ReturnPartiallyDamagedAndAccepted:
                invoiceItemsStatus = Enum.GetNames(typeof(InvoiceItemStatus)).ToList();
                itemsStatusSelectedVal = nameof(InvoiceItemStatus.Accepted);
                break;

        }
        return (invoiceItemsStatus , itemsStatusSelectedVal);
    }
    public static string FixNumber(string number)
    {
        if (number.StartsWith("00"))
        {
            number = number.ReplaceFirst("00", "+");
        }

        else if (number.StartsWith("05"))
        {
            number = number.ReplaceFirst("05", "+9665");
        }
        else if (number.StartsWith("5"))
        {
            number = number.ReplaceFirst("5", "+9665");
        }
        else if (number.StartsWith("+"))
        {
            number = number;
        }
        else
        {
            number = "+" + number;
        }

        return number;
    }

    public static string FixNumberForUnifonic(string number)
    {
        number = number.Replace(" ", "");
        number = number.Replace("(", "");
        number = number.Replace(")", "");
        number = number.Replace("?", "0");
        number = number.Replace("?", "1");
        number = number.Replace("?", "2");
        number = number.Replace("?", "3");
        number = number.Replace("?", "4");
        number = number.Replace("?", "5");
        number = number.Replace("?", "6");
        number = number.Replace("?", "7");
        number = number.Replace("?", "8");
        number = number.Replace("?", "9");
        number = number.Replace("+", "");


        if (number.StartsWith("00"))
        {
            number = number.ReplaceFirst("00", "");
        }
        else if (number.StartsWith("05"))
        {
            number = number.ReplaceFirst("05", "9665");
        }
        else if (number.StartsWith("5") && number.Length <= 9)
        {
            number = number.ReplaceFirst("5", "9665");
        }

        return number;
    }
    public static string ReplaceFirst(this string text, string search, string replace)
    {
        int pos = text.IndexOf(search);
        if (pos < 0)
        {
            return text;
        }
        return text.Substring(0, pos) + replace + text.Substring(pos + search.Length);
    }

    public static string GenerateSignature(string passPhrase, Dictionary<string, string> data)
    {
        data.Remove("signature");
        var dataString = data.OrderBy(x => x.Key)
            .Select(x => $"{x.Key}={x.Value}")
            .Aggregate((x, y) => $"{x}{y}");

        var dataBytes = Encoding.UTF8.GetBytes($"{passPhrase}{dataString}{passPhrase}");
        var signature = SHA256.Create().ComputeHash(dataBytes);
        return BitConverter.ToString(signature).Replace("-", string.Empty).ToLower();
    }



    public static bool ValidateSignature(string signature, string passPhrase, Dictionary<string, string> data)
    {
        var generatedSignature = GenerateSignature(passPhrase, data);
        return signature == generatedSignature;
    }


    public static String GetHash(String text, String key)
    {
        // change according to your needs, an UTF8Encoding
        // could be more suitable in certain situations
        ASCIIEncoding encoding = new ASCIIEncoding();

        Byte[] textBytes = encoding.GetBytes(text);
        Byte[] keyBytes = encoding.GetBytes(key);

        Byte[] hashBytes;

        using (HMACSHA256 hash = new HMACSHA256(keyBytes))
            hashBytes = hash.ComputeHash(textBytes);

        return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
    }
    private static string FixBase64String(string str)
    {
        while (str.Length % 4 != 0)
        {
            str = str.PadRight(str.Length + 1, '=');
        }
        return str.Replace("-", "+").Replace("_", "/");
    }
    public static double CalucRating(int rateSum, int rateCount)
    {
        if (rateSum > 0 && rateCount > 0)
        {
            var ratingPercent = ((rateSum * 100) / rateCount) / 5;
            return (((double)ratingPercent / 100) * 5);
        }
        return 0;

    }
    public static Dictionary<string, TValue> ToDictionary<TValue>(object obj)
    {
        var json = JsonConvert.SerializeObject(obj);
        var dictionary = JsonConvert.DeserializeObject<Dictionary<string, TValue>>(json);
        return dictionary;
    }

    public static string SelectByLanguage(string language, string en, string ar, string fr)
    {

        if (language == "ar")
        {
            return ar;
        }
        else if (language == "en")
        {
            return en;
        }
        else if (language == "fr")
        {
            return fr;
        }
        else
        {
            return en;
        }
    }
    public static T GetJson<T>(string obj)
    {
        var dictionary = JsonConvert.DeserializeObject<T>(obj);
        return dictionary;
    }
    public static List<DateTime> GetWeekdayInRange(DateTime today, DateTime from, DateTime to,
        DayOfWeek day, int durationBeforeOrder, DateTime timeFrom, bool allDay)
    {
        const int daysInWeek = 7;
        var result = new List<DateTime>();
        TimeSpan time = timeFrom.TimeOfDay;
        DateTime dateTodayWithTime = today.Date.Add(time);
        var daysToAdd = ((int)day - (int)from.DayOfWeek + daysInWeek) % daysInWeek;

        do
        {
            from = from.AddDays(daysToAdd);
            if (from.Date <= to.Date)
            {
                if (from.Date == today.Date && (allDay || today <= dateTodayWithTime.AddHours(-durationBeforeOrder)))
                {

                    result.Add(today);
                }
                else if (from.Date != today.Date && from.Date >= today.Date && (allDay || today <= from.Date.Add(time).AddHours(-durationBeforeOrder)))
                {
                    result.Add(from);
                }

                daysToAdd = daysInWeek;
            }

        } while (from.Date < to.Date);
        return result;
    }
    public static string RNGCharacterMask(string? existKey = null)
    {
        if (!string.IsNullOrEmpty(existKey))
        {
            return existKey;
        }
        int maxSize = 15;
        char[] chars = new char[62];
        string a;
        a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
        chars = a.ToCharArray();
        int size = maxSize;
        byte[] data = new byte[1];
        RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();
        crypto.GetNonZeroBytes(data);
        size = maxSize;
        data = new byte[size];
        crypto.GetNonZeroBytes(data);
        StringBuilder result = new StringBuilder(size);
        foreach (byte b in data)
        { result.Append(chars[b % (chars.Length - 1)]); }
        return result.ToString();
    }

    public static string GenerateKey(int maxSize = 10)
    {
        char[] chars = new char[62];
        string a;
        a = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
        chars = a.ToCharArray();
        int size = maxSize;
        byte[] data = new byte[1];
        RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();
        crypto.GetNonZeroBytes(data);
        size = maxSize;
        data = new byte[size];
        crypto.GetNonZeroBytes(data);
        StringBuilder result = new StringBuilder(size);
        foreach (byte b in data)
        { result.Append(chars[b % (chars.Length - 1)]); }
        return result.ToString();
    }

    public static Func<List<int>, bool> MatchRate(int? rate = 0)
    {
        return e => (Math.Round(CalucRating(e.Sum(), e.Count)) == rate);
    }
    public static decimal CalculatePriceWithTax(this decimal price, int tax)
    {
        double taxRate = (double)tax / 100;
        var res = decimal.Round(price + (price * (decimal)taxRate), 2, MidpointRounding.AwayFromZero);
        return res;
    }
    public static decimal CalculateTaxFromPriceWithTax(this decimal priceWithTax, int tax)
    {
        decimal taxRate = (decimal)tax / 100;
        var res = decimal.Round(priceWithTax - (priceWithTax / (1 + taxRate)), 2, MidpointRounding.AwayFromZero);
        return res;
    }
    public static decimal CalculatePriceWithDiscountPercent(this decimal price, decimal discount)
    {
        var res = discount / 100;
        return res <= 0 ? 0 : decimal.Round(price - (price * res), 2, MidpointRounding.AwayFromZero);
    }

    public static decimal CalculatePriceWithDiscount(this decimal price, decimal discount)
    {
        var res = price - discount;
        return res <= 0 ? 0 : decimal.Round(price - discount, 2, MidpointRounding.AwayFromZero);
    }

    public static CultureInfo GetCultureInfo(string code)
    {
        return new CultureInfo(code);
    }
    public static string GenerateRandomPassword(int length, bool numbersOnly = false)
    {
        string allowedChars = "";
        if (numbersOnly)
        {
            allowedChars = "0123456789";
        }
        else
        {
            allowedChars = "abcdefghigklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        }

        char[] chars = new char[length];
        Random rd = new Random();
        for (int i = 0; i < length; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }
        return new string(chars);
    }
    public static string? GetAppleUrls(bool sandbox, string urlFor)
    {

        return urlFor switch
        {
            "Subscription" => sandbox ? Config.AppleSandboxSubscriptionURL : Config.AppleSubscriptionURL,
            "VerifyReceipt" => sandbox ? Config.AppleSandboxVerifyReceiptURL : Config.AppleVerifyReceiptURL,
            _ => null
        };
    }
    public static async Task<MemoryStream?> GetObject(string fileName, string bucket)
    {
        // connecting to the client
        var clientInfo = new AmazonS3Client(Config.RegionEndpoint);
        if (Config.Env != SysEnvironment.Production)
        {
            clientInfo = new AmazonS3Client(Config.AWSAccessKey, Config.AWSSecretKey, Config.RegionEndpoint);
        }


        using (var client = clientInfo)
        {
            try
            {
                GetObjectRequest request = new GetObjectRequest
                {
                    BucketName = bucket,
                    Key = fileName
                };
                using (GetObjectResponse response = await client.GetObjectAsync(request))
                using (var responseStream = response.ResponseStream)
                {
                    var stream = new MemoryStream();
                    await responseStream.CopyToAsync(stream);
                    stream.Position = 0;
                    return stream;
                }
            }
            catch (Exception exception)
            {
            }

        }
        return null;
    }
    public static async Task<IdentityResultViewModel> PutAPIObject(IFormFile file, string fileName, string bucket)
    {
        var model = new IdentityResultViewModel();
        var errorMessage = new List<ErrorRequestViewModel>();

        try
        {
            // connecting to the client
            var client = new AmazonS3Client(Config.RegionEndpoint);
            if (Config.Env == SysEnvironment.Development)
            {
                client = new AmazonS3Client(Config.AWSAccessKey, Config.AWSSecretKey, Config.RegionEndpoint);
            }



            // get the file and convert it to the byte[]
            byte[] fileBytes = new byte[file.Length];
            file.OpenReadStream().Read(fileBytes, 0, int.Parse(file.Length.ToString()));

            // create unique file name for prevent the mess
            //  var fileName = Guid.NewGuid() + file.FileName;

            PutObjectResponse response = null;
            using (var stream = new MemoryStream(fileBytes))
            {
                var request = new PutObjectRequest
                {
                    BucketName = bucket,
                    Key = fileName,
                    InputStream = stream,
                    ContentType = file.ContentType,
                    //CannedACL = S3CannedACL.PublicRead,
                };

                response = await client.PutObjectAsync(request);
            };

            if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                // this model is up to you, in my case I have to use it following;
                model.Succeeded = true;
                return model;
            }
        }
        catch (Exception ex)
        {
            model.Succeeded = false;
            errorMessage.Add(new ErrorRequestViewModel { Description = ex.Message });
            model.Errors = errorMessage;
            return model;
        }

        model.Succeeded = false;
        errorMessage.Add(new ErrorRequestViewModel { Description = "Image Upload Failed" + file.FileName });
        model.Errors = errorMessage;
        return model;
    }


    public static string ConvertStringToEnum<T>(string status)
    {
        Enum name = (Enum)Enum.Parse(typeof(T), status);
        return name.DisplayName();
    }
    public static string ConvertHtmlToPlainTxt(string text)
    {
        return Regex.Replace(text, @"<(.|\n)*?>", "");
    }
    public static double? GetDiscount(this double? price, double? discount)
    {
        if (discount != null && discount > 0)
        {
            double? discounted_price = (price - (price * discount / 100));
            return discounted_price;

        }
        return price;
    }
    public static decimal VatPrice(decimal price, int vat)
    {
        return (price / 100) * vat;
    }
    public static double CalculateIncloudVat(double price, double vat)
    {
        double CR = (vat + 100) / 100;
        return price * CR;
    }
    public static decimal VatCost(decimal incVAT, int vat)
    {
        decimal cPrice = (decimal)(vat + 100) / 100;
        decimal tCost = incVAT * cPrice;
        return tCost - incVAT;
    }

    public static decimal GetPrice(decimal vat, decimal priceIncludeVat)
    {
        return priceIncludeVat - vat;
    }

    public static double? GetAmount(this double? price, double? discount)
    {
        if (discount != null && discount > 0)
        {
            double? discounted_price = (price * discount / 100);
            return discounted_price;
        }
        return price;
    }
    public static HtmlString StringEnumDisplayNameFor(this Enum item)
    {
        var type = item.GetType();
        var member = type.GetMember(item.ToString());
        CustomAttributeData displayName = (CustomAttributeData)member[0].CustomAttributes.FirstOrDefault();

        if (displayName != null)
        {
            return new HtmlString(displayName.ConstructorArguments.FirstOrDefault().Value.ToString());
        }

        return new HtmlString(item.ToString());
    }
    public static string GenerateHashKey(string eventId)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(eventId));
            StringBuilder sb = new StringBuilder();

            foreach (byte b in hashBytes)
            {
                sb.Append(b.ToString("x2"));// Convert each byte to its hexadecimal representation
            }

            return sb.ToString();
        }
    }
    public static string GenerateAppleJwtToken(IConfiguration _configuration)
    {


        var header = new Dictionary<string, object>()
        {
            { "alg", "ES256" },
            { "kid", "QB4U6Z3WYN" },
            { "typ", "JWT" }
        };

        var payload = new Dictionary<string, object>
        {
            { "iss", "69a6de90-d1f9-47e3-e053-5b8c7c11a4d1" },
            { "iat", DateTimeOffset.UtcNow.ToUnixTimeSeconds() },
            { "exp", DateTimeOffset.UtcNow.AddMinutes(15).ToUnixTimeSeconds() },
            { "aud", "appstoreconnect-v1" },
            { "bid", "sa.sela.datamx" }

        };
        var privateKey = _configuration["Authentication:Apple:TokenKey"];

        using (ECDsa key = ECDsa.Create())
        {
            key.ImportPkcs8PrivateKey(Convert.FromBase64String(privateKey), out _);
            string token = JWT.Encode(payload, key, JwsAlgorithm.ES256, header);
            return token;

        }

        return null;
    }
    public static string GetClientToken()
    {
        return Guid.NewGuid().ToString() + Guid.NewGuid().ToString();
    }
    public static string GetClientId()
    {
        return Guid.NewGuid().ToString().Replace("-", "");
    }


    public static List<SelectListItem> ToSelectList<TEnum>(this TEnum obj) where TEnum : struct, IComparable, IFormattable, IConvertible
    {
        return new SelectList(Enum.GetValues(typeof(TEnum))
            .OfType<Enum>()
            .Select(x => new SelectListItem
            {
                Text = Enum.GetName(typeof(TEnum), x),
                Value = (Convert.ToInt32(x))
                    .ToString()
            }), "Value", "Text").ToList();
    }


    public static MemoryCacheEntryOptions GetCacheEntryOptionMinute()
    {
        return new MemoryCacheEntryOptions
        {
            // AbsoluteExpiration = DateTime.Now.AddMinutes(AbsoluteExpirationMinute),
            // SlidingExpiration = TimeSpan.FromMinutes(SlidingExpirationMinute),
            //
            AbsoluteExpiration = DateTime.Now.AddMinutes(1),
            SlidingExpiration = TimeSpan.FromMinutes(1),
            Size = 1024,
        };
    }





  
    public static string GetLanguage(HttpRequest request)
    {
        var language = string.IsNullOrEmpty(request.Headers["language"]) ? "en" : request.Headers["language"].ToString();
        return language;
    }
    public static string? GetPictureBaseUrl(bool? apiAssets = false)
    {
        return apiAssets != null && apiAssets.Value ? Config.PictureBaseURL : Config.ImageflowS3Key;
    }

    public static string? GetIpAddress(IHttpContextAccessor _httpContextAccessor)
    {
        var ipAddress = string.IsNullOrEmpty(_httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"]) ? "0:0:0:1" :
            _httpContextAccessor.HttpContext.Request.Headers["X-Forwarded-For"].ToString();
        return ipAddress;
    }

    public static string? GetUserId(IHttpContextAccessor _httpContextAccessor, UserManager<ApplicationUser> _userManager)
    {
        var updatedByUserId = _httpContextAccessor?.HttpContext?.User != null ? _userManager.GetUserId(_httpContextAccessor?.HttpContext?.User) ??
            Config.AdminUserId : Config.AdminUserId;
        return updatedByUserId;
    }


    public static string? GetUserId(ClaimsPrincipal user)
    {
        // Retrieve the user's unique identifier (user ID)
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);

        // Check if the claim exists
        if (userIdClaim != null)
        {
            return userIdClaim.Value;
        }
        else
        {
            // Handle the case where the user ID claim is not found
            return null;
        }
    }
    


    public static MemoryCacheEntryOptions GetCacheEntryOptionSecond()
    {
        return new MemoryCacheEntryOptions
        {
            AbsoluteExpiration = DateTime.Now.AddSeconds(Config.AbsoluteExpirationSecond),
            SlidingExpiration = TimeSpan.FromSeconds(Config.SlidingExpirationSecond),
            Size = 1024,
        };
    }

    public static async Task<bool> PutObject(IFormFile file, string fileName, string bucket)
    {
        try
        {
            // connecting to the client
            var client = new AmazonS3Client(Config.RegionEndpoint);
            if (Config.Env != SysEnvironment.Production)
            {
                client = new AmazonS3Client(Config.AWSAccessKey, Config.AWSSecretKey, Config.RegionEndpoint);
            }

            // get the file and convert it to the byte[]
            byte[] fileBytes = new byte[file.Length];
            file.OpenReadStream().Read(fileBytes, 0, int.Parse(file.Length.ToString()));

            // create unique file name for prevent the mess
            //  var fileName = Guid.NewGuid() + file.FileName;

            PutObjectResponse response = null;
            using (var stream = new MemoryStream(fileBytes))
            {
                var request = new PutObjectRequest
                {

                    BucketName = bucket,
                    Key = fileName,
                    InputStream = stream,
                    ContentType = file.ContentType,
                    //CannedACL = S3CannedACL.PublicRead,
                };

                response = await client.PutObjectAsync(request);
            };

            if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                // this model is up to you, in my case I have to use it following;
                return true;
            }
        }
        catch (Exception ex)
        {
            return false;

        }

        return false;
    }
    
    public static async Task<(bool,Exception?)> PutVoiceObject(IFormFile file, string fileName, string bucket, string? contentType =null)
    {
        try
        {
            // connecting to the client
            var client = new AmazonS3Client(Config.RegionEndpoint);
            if (Config.Env != SysEnvironment.Production)
            {
                client = new AmazonS3Client(Config.AWSAccessKey, Config.AWSSecretKey, Config.RegionEndpoint);
            }

            // get the file and convert it to the byte[]
            byte[] fileBytes = new byte[file.Length];
            file.OpenReadStream().Read(fileBytes, 0, int.Parse(file.Length.ToString()));

            // create unique file name for prevent the mess
            //  var fileName = Guid.NewGuid() + file.FileName;

            PutObjectResponse response = null;
            using (var stream = new MemoryStream(fileBytes))
            {
                var request = new PutObjectRequest
                {

                    BucketName = bucket,
                    Key = fileName,
                    InputStream = stream,
                    ContentType = contentType  ?? file.ContentType,
                };

                response = await client.PutObjectAsync(request);
            };

            if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                // this model is up to you, in my case I have to use it following;
                return (true,null);
            }
        }
        catch (Exception ex)
        {
            return (false, ex);

        }

        return (false,null);
    }
}