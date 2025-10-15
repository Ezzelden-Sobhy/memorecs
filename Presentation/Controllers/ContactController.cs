using Application.Service.Interface;
using Application.ViewModels.Feedbacks;
using Microsoft.AspNetCore.Mvc;
using reCAPTCHA.AspNetCore;

namespace Presentation.Controllers

{
    public class ContactController : Controller
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IRecaptchaService _recaptcha;


        public ContactController(IFeedbackService feedbackService, IRecaptchaService recaptcha)
        {
            _feedbackService = feedbackService;
            _recaptcha = recaptcha;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactForm(string language, FeedbackDTO feedbackDto)
        {
            var recaptcha = await _recaptcha.Validate(Request);
            if (!recaptcha.success || recaptcha.score < 0.9)
                return Json(new { status = "failed", message = language == "ar" ? "هناك خطأ ما!" : "Something went wrong!" });

            if (ModelState.IsValid)
            {
                var result = await _feedbackService.AddAsync(feedbackDto, language);
                if (result)
                {
                    return Json(new { status = "success" });
                }
            }

            return Json(new { status = "failed", message = language == "ar" ? "هناك خطأ ما!" : "Something went wrong!" });

        }

    }
}
