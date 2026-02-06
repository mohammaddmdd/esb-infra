using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.CustomValidations
{
    public class RequireHeaderOutgoingName : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (validationContext.ObjectInstance is TransformHeaderUpdateDTO)
            {
                return ValidationResult.Success;
            }
            else
            {
                var command = (BaseHeaderUpdateDTO)validationContext.ObjectInstance;
                if (!string.IsNullOrEmpty(command.OutgoingName))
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
}
