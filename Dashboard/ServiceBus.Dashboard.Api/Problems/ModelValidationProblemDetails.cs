using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;

namespace ServiceBus.Dashboard.Api.Problems
{
    public class ModelValidationProblemDetails : ValidationProblemDetails
    {
        public ModelValidationProblemDetails(IStringLocalizer stringLocalizer,ModelStateDictionary modelState)
            : base(modelState)
        {
            Status = StatusCodes.Status400BadRequest;
            Type = ProblemDetailsTypes.MODEL_VALIDATION;
            // Detail = "Please refer to the errors property for additional details.";
            Detail = stringLocalizer["ValidationErrors"].Value;
            Title = "Model is not valid";
        }

        public ModelValidationProblemDetails(IStringLocalizer stringLocalizer,string key, string error)
        {
            Errors.Add(key, new[] { error });

            Status = StatusCodes.Status400BadRequest;
            Type = ProblemDetailsTypes.MODEL_VALIDATION;
            //  Detail = "Please refer to the errors property for additional details.";
            Detail = stringLocalizer["ValidationErrors"].Value;
            Title = "Model is not valid";
        }
    }
}