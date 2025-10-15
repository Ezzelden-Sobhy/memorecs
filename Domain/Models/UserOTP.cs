using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models;
public class UserOTP
{
    public int Id { get; set; }

    [Display(Name = "User")]
    public string ApplicationUserId { get; set; }

    [Display(Name = "Code")]
    public string Code { get; set; }

    [Display(Name = "OTP Status")]
    [DefaultValue(OTPStatus.Pending)]
    public OTPStatus OTPStatus { get; set; }

    [Display(Name = "OTP For")]
    public OTPFor OTPFor { get; set; }

    [Display(Name = "Update Date")]
    public DateTime UpdateDate { get; set; }

    [Display(Name = "Request Count")]
    [DefaultValue(0)]
    public int ResendCount { get; set; }

    [Display(Name = "Try Count")]
    [DefaultValue(0)]
    public int TryCount { get; set; }

    public ApplicationUser? ApplicationUser { get; set; }
}


public enum OTPStatus
{
    [Display(Name = "Pending")]
    Pending = 1,
    [Display(Name = "Approved")]
    Approved,
    [Display(Name = "Expired")]
    Expired,
    [Display(Name = "Not Exist")]
    NotExist,
    [Display(Name = "Already Approved")]
    AlreadyApproved,

}
public enum OTPFor
{
    [Display(Name = "Register")]
    Register,
    [Display(Name = "Forget Password")]
    ForgetPassword,
    [Display(Name = "Login")]
    Login
}


