using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace ServiceBus.Dashboard.Api.SharedModel.CustomValidations
{
    public class RSAKeyAttribute: ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (string.IsNullOrEmpty(value?.ToString().Trim()))
            {
                return ValidationResult.Success;
            }

            try
            {
                if (value != null)
                {
                    using (var rSACryptoServiceProvider = new RSACryptoServiceProvider())
                    {
                        rSACryptoServiceProvider.FromXmlString(value.ToString());
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception)
            {
                string errorMessage = FormatErrorMessage(ErrorMessageString);
                return new ValidationResult(errorMessage);
            }

        }
    }
}
