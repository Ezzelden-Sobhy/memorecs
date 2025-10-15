using Ganss.Xss;
using System.ComponentModel.DataAnnotations;

namespace IoC.Services.Filters
{
    //if the attribute had any special characters that would be sanitized return an invalid model
    public class HtmlVerifier : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
                return true;

            var sanitized = new HtmlSanitizer().Sanitize(value as string);
            return sanitized == value as string;
        }
    }

}
