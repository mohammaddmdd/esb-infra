using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.CustomValidations
{
    public class RequireSoapTargetNamespace : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {

            var command = (CreateModuleCommand)validationContext.ObjectInstance;
            if (command.ModuleType == ModuleType.Soap)
            {
                if(value!=null && !string.IsNullOrWhiteSpace(value.ToString()))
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
