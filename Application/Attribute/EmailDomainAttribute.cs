using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Application.Attribute;

public class EmailDomainAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is string email && Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult("Email must contain a valid domain.");
    }
}
