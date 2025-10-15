using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants
{
    public enum BlockType
    {
        [Display(Name = "Contact Us")]
        Contactus,
        [Display(Name = "About Us")]
        AboutUs,
        [Display(Name = "Privacy")]
        Privacy,
        [Display(Name = "Terms")]
        Terms,
        [Display(Name = "About Application")]
        AboutApplication,
        [Display(Name = "Banners Details")]
        BannerSection,
        [Display(Name = "Feedback Admin")]
        FeedbackEmailToAdmin,
        [Display(Name = "Feedback User")]
        FeedbackEmailToUser,
        [Display(Name = "Forgot Password")]
        ForgotPassword,
        [Display(Name = "Notify Admin Subscription")]
        NotifyAdminForSubscription,
        [Display(Name = "Notify User Subscription")]
        NotifyUserForSubscription,
        [Display(Name = "Information Content")]
        InformationDesk,
        [Display(Name = "Brief Steps")]
        BriefSteps

    }
}
