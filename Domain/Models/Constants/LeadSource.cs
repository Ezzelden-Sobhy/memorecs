using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum LeadSource
{
 [Display(Name = "Other")]
 Other,
 [Display(Name = "Website form submission")]
 Website,
 [Display(Name = "Referral from an existing client or customer")]
 Referral,
 [Display(Name = "Social media (e.g., Facebook, LinkedIn)")]
 SocialMedia,
 [Display(Name = "Advertisement (e.g., Google Ads, sponsored content)")]
 Advertisement,
 [Display(Name = "Email marketing campaign")]
 Email,
 [Display(Name = "Trade shows or events")]
 Trade,
 [Display(Name = "Cold calls")]
 ColdCalls,
}

