using Domain.Models.ManageUser;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    // Add profile data for application users by adding properties to the ApplicationUser class

    public class ApplicationUser : IdentityUser<string>
    {
        public string? CreatedById { get; set; }
        public string? UpdatedById { get; set; }
        public UserInfo? UserInfo { get; set; }
        public LoginInfo? LoginInfo { get; set; }
        public BankInfo? BankInfo { get; set; }
        public MedicalInfo? MedicalInfo { get; set; }
        public MediaInfo? MediaInfo { get; set; }
        public OtherInfo? OtherInfo { get; set; }
        
        public ICollection<UserWithLanguage>? UserWithLanguages { get; set; }

        [Display(Name = "Deleted")]
        [DefaultValue(false)]
        public bool Deleted { get; set; }

        [Display(Name = "Active")]
        public bool Active { get; set; }

        public virtual ICollection<ApplicationUserRole>? UserRoles { get; } = new List<ApplicationUserRole>();

        public ICollection<SNSSubscription>? SNSSubscription { get; set; }


        [Display(Name = "Created On Utc")]
        public DateTime CreatedOnUtc { get; set; } = Extantion.AddUtcTime();

        [Display(Name = "Updated On Utc")]
        public DateTime UpdatedOnUtc { get; set; } = Extantion.AddUtcTime();

        public ICollection<UserOTP>? UserOTPs { get; set; }
        public ApplicationUser? CreatedBy { get; set; }
        public ApplicationUser? UpdatedBy { get; set; }
        public Distributor.Distributor? Distributor { get; set; }
        public ICollection<UserQrCode>? UserQrCode { get; set; }

    }
}
