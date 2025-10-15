using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Domain.Models;

namespace Application.ViewModels
{


    public class IdentityResultViewModel {
        public IEnumerable<ErrorRequestViewModel> Errors { get; set; }
        public bool Succeeded { get; set; }
        public int? ItemId { get; set; }
        public string UserId { get; set; }
        public string Msg { get; set; }
        public TokenApiViewModel Data { get; set; }
    }

    public class ErrorRequestViewModel {
        public string? Code { get; set; }
        public string? Description { get; set; }
    }
    public class ResponseModel {
        public string? Status { get; set; }
        public string? Message { get; set; }
        public List<object>? Data { get; set; }
    }

    public class DeleteResponse
    {
        public bool Result { get; set; }
        public string? Msg { get; set; }
    }

    public enum PhotoType
    {
        Web,
        WebSmall,
        Mobile
    }

    public class ResendCode
    {

        [Required(ErrorMessage = "MobileNumberRequired")]
        [Display(Name = "Mobile")]
        [RegularExpression(@"^(\+\d{1,3}[- ]?)?\d{10}$", ErrorMessage = "MobileNumberRequired")]
        public string Mobile { get; set; }
        public OTPFor OTPFor { get; set; }
    }
    public class OTPResponseViewModel
    {
        public OTPStatus OTPStatus { get; set; }
        public string Message { get; set; }
        public string Code { get; set; }
        public bool Resend { get; set; }
        public bool Try { get; set; }
        public int? ResendLimit { get; set; }
        public int? TryLimit { get; set; }
    }
    public class WebContentResponseDetails {
        public APIStatus? Status { get; set; }
        public SharedB2BAndB2CVM? BTB { get; set; }
        public SharedB2BAndB2CVM? BTC { get; set; }
    }
    
    public class SharedB2BAndB2CVM {
        public int Id { get; set; }

        public string Name { get; set; }
        public string? Image { get; set; }

        public string? SRC { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public MemoryStream? FileStreem { get; set; }
                
        public bool RestrictedContent { get; set; }
        
        public List<int> Groups { get; set; }

        [DefaultValue(false)]
        public bool Compressed { get; set; }

        public string? CompressedFile { get; set; }
    }
    public class VerifyReceiptRequest {

        [JsonPropertyName("receipt-data")]
        public string receipt_data { get; set; }
        
        
        [JsonPropertyName("password")]
        public string password { get; set; }
        
        
        [JsonPropertyName("exclude-old-transactions")]
        public bool exclude_old_transactions { get; set; }
    }
    
    
    public class VerifyReceiptResponse {

        [JsonPropertyName("environment")]
        public string environment { get; set; }
        
        
        [JsonPropertyName("latest_receipt_info")]
        public List<VerifyReceiptLastReceiptReceiptResponse>? latest_receipt_infos { get; set; }
        
        
        [JsonPropertyName("pending_renewal_info")]
        public List<pending_renewal_info>? pending_renewal_info { get; set; }
        
        
        [JsonPropertyName("exclude-old-transactions")]
        public bool exclude_old_transactions { get; set; }
    }

    public class VerifyReceiptLastReceiptReceiptResponse {
        

        [JsonPropertyName("product_id")]
        public string product_id { get; set; }
        [JsonPropertyName("transaction_id")]
        public string transaction_id { get; set; }
        [JsonPropertyName("original_transaction_id")]
        public string original_transaction_id { get; set; }
        
        [JsonPropertyName("expires_date")]
        public string expires_date { get; set; }
        
        [JsonPropertyName("expires_date_ms")]
        public string expires_date_ms { get; set; }
    } 
    public class pending_renewal_info {
        

        [JsonPropertyName("auto_renew_product_id")]
        public string? auto_renew_product_id { get; set; }
        [JsonPropertyName("auto_renew_status")]
        public string? auto_renew_status { get; set; }
        [JsonPropertyName("original_transaction_id")]
        public string? original_transaction_id { get; set; }
    } 
    
    public class UpdateSubscriptionRequest {
        public string? subscriptionId { get; set; }
        public string? transactionId { get; set; }
        public string? originalTransactionId { get; set; }
        public string? transactionReceipt { get; set; }
    }


    public enum SortByDate {
        All,
        Today,
        Yesterday,
        Last7Days,
        Last30Days,
        ThisMonth,
        LastMonth,
        DateRange,
    }

    public class JahezApiViewModel {


        [Required(ErrorMessage = "Email Required")]
        [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "FullName Required")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Required")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "Required")]
        [StringLength(30, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        public string Password { get; set; }

    }
    public sealed record CursorResponse<T>(T Data);

    public class APIResponse
    {
        public string Result { get; set; }
        public string? Msg { get; set; }
        public object? Data { get; set; }
    }

    public class APIResponse<T>
    {
        public string Result { get; set; }
        public string? Msg { get; set; }
        public T? Data { get; set; }
    }

    public class AllowToBook
    {
        public bool Allow { get; set; }
        public decimal Price { get; set; }
    }

    public class DashboardReportsVM
    {
        public int Users { get; set; }
        public int EventOrdersCount { get; set; }
        public int BookingOrdersCount { get; set; }
        public int TrainerOrdersCount { get; set; }

        [JsonPropertyName("paymentMethods")]
        public List<DonutChartVM>? PaymentMethods { get; set; } = new List<DonutChartVM> { new DonutChartVM { Label = "None", Value = 0 } };
        [JsonPropertyName("paymentStatus")]
        public List<DonutChartVM>? PaymentStatusCount { get; set; } = new List<DonutChartVM> { new DonutChartVM { Label = "None", Value = 0 } };
        [JsonPropertyName("orders")]
        public List<CurvedChartVM>? Orders { get; set; } = new List<CurvedChartVM> {};
        [JsonPropertyName("sales")]
        public List<DonutChartVM>? Sales { get; set; } = new List<DonutChartVM> {};
    }

    public class DonutChartVM
    {
        [JsonPropertyName("label")]
        public string? Label { get; set; }

        [JsonPropertyName("value")]
        public int Value { get; set; }
    }

    public class CurvedChartVM
    {
        [JsonPropertyName("period")]
        public string Period { get; set; }

        [JsonPropertyName("element2")]
        public int Canceled { get; set; }

        [JsonPropertyName("element1")]
        public int Succeeded { get; set; }   
        

    }

    public enum APIStatus {
        [Display(Name = "Approved")]
        Approved = 1,
        [Display(Name = "Pending")]
        Pending = 2,
        [Display(Name = "Canceled")]
        Canceled = 3,
        [Display(Name = "Reject")]
        Reject = 4,
        [Display(Name = "Failed")]
        Failed = 5,
        [Display(Name = "Success")]
        Success = 6,
        [Display(Name = "Already Approved")]
        AlreadyApproved = 8,
        [Display(Name = "Expired")]
        Expired = 9,
        [Display(Name = "Not Exist")]
        NotExist = 10,
    }



    public class GoogleNotification {
        public class DataPayload {

        }
        public class NotificationPayload : DataPayload {
            [JsonPropertyName("title")]
            public string Title { get; set; }
            [JsonPropertyName("body")]
            public string Body { get; set; }
        }

        public class EventPayload : DataPayload {
            [JsonPropertyName("type")]
            public string Type { get; set; } = "event";

            [JsonPropertyName("id")]
            public string Id { get; set; }

            [JsonPropertyName("enName")]
            public string EnName { get; set; }

            [JsonPropertyName("arName")]
            public string ArName { get; set; }
        }
        [JsonPropertyName("priority")]
        public string Priority { get; set; } = "high";
        
        [JsonPropertyName("to")]
        public string To { get; set; } 
        [JsonPropertyName("data")]
        public DataPayload Data { get; set; }

        [JsonPropertyName("notification")]
        public NotificationPayload Notification { get; set; }
    }

    public class FcmSettings {
        public string SenderId { get; set; }

        public string ServerKey { get; set; }
    }

}
