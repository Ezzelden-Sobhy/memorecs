using Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace Application.Attribute;

public class FutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is DateTime dateTime)
        {
            if (dateTime.Date < Extantion.AddUtcTime().Date)
            {
                return new ValidationResult("The date cannot be in the past.");
            }
        }

        return ValidationResult.Success;
    }
}