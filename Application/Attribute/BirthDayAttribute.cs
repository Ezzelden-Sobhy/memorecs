using Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace Application.Attribute;

public class BirthDayAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is not null && value is DateTime dateTime)
        {
            if (dateTime.Date >= Extantion.AddUtcTime().Date)
            {
                return new ValidationResult("The date cannot be in the future.");
            }
        }

        return ValidationResult.Success;
    }
}