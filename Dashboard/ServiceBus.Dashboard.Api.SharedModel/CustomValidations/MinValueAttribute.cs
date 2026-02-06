using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.CustomValidations
{
    public class MinValueAttribute : ValidationAttribute
    {
        private int min;

        public MinValueAttribute(int min)
        {
            this.min = min;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(value.ToString()))
            {
                if ((System.Convert.ToDecimal(value)) >= min)
                {
                    return ValidationResult.Success;
                }
                else
                {
                    string errorMessage = FormatErrorMessage(ErrorMessageString);
                    return new ValidationResult(errorMessage);
                }
            }
            else
            {
                return ValidationResult.Success;
            }
        }
    }
}
