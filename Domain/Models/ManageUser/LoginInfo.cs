using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public partial class LoginInfo {

    [Display(Name = "Login Device")]
    public string? LoginDevice { get; set; }

    [Display(Name = "Login IP Address")]
    public string? LoginIPAddress { get; set; }

    [Display(Name = "Login IP City")]
    public string? LoginIpCity { get; set; }

    [Display(Name = "Login IP Country")]
    public string? LoginIpCountry { get; set; }

    [Display(Name = "Login Location")]
    public string? LoginLocation { get; set; }


    [Display(Name = "Register Device")]
    public string? RegisterDevice { get; set; }

    [Display(Name = "Register IP Address")]
    public string? RegisterIPAddress { get; set; }

    [Display(Name = "Register IP City")]
    public string? RegisterIpCity { get; set; }

    [Display(Name = "Register IP Country")]
    public string? RegisterIpCountry { get; set; }

    [Display(Name = "Register Location")]
    public string? RegisterLocation { get; set; }



    [Display(Name = "Refresh Token")]
    public string? RefreshToken { get; set; }

    [Display(Name = "Refresh Token Expiry UTC")]
    public DateTime? RefreshTokenExpiryUTC { get; set; }

    [Display(Name = "Mobile App Id")]
    public string? MobileAppId { get; set; }

    [Display(Name = "Language")]
    public string? Language { get; set; }

    [DefaultValue(false)]
    public bool IsMobileDevice { get; set; }

    [Display(Name = "Headers")]
    public string? Headers { get; set; }


    public string? EndpointArn { get; set; }

    public bool HasTopic { get; set; }
    public string? TopicArn { get; set; }

}
