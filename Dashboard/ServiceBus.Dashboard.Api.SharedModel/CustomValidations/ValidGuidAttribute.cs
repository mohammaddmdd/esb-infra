using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.CustomValidations
{
    public class ValidGuidAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (string.IsNullOrEmpty(value.ToString().Trim()))
            {
                return ValidationResult.Success;
            }

            if (Guid.TryParse(value.ToString(), out _))
            {
                return ValidationResult.Success;
            }
            else
            {
                string errorMessage = FormatErrorMessage(ErrorMessageString);
                return new ValidationResult(errorMessage);
            }
        }
    }
}