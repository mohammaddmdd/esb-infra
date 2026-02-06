using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace ServiceBus.Dashboard.Api.SharedModel.CustomValidations
{
    public class MobileNumberAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {

            var mobileNumber = value?.ToString().Trim();
            if (string.IsNullOrEmpty(mobileNumber))
            {
                return ValidationResult.Success;
            }

            if (mobileNumber.Length != 11 || !double.TryParse(mobileNumber, out _))
            {
                string errorMessage = FormatErrorMessage(ErrorMessageString);
                return new ValidationResult(errorMessage);
            }
            return ValidationResult.Success;
        }
    }
}
