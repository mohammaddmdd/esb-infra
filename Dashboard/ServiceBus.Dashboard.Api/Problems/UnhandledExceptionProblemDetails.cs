using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace ServiceBus.Dashboard.Api.Problems
{
    public class UnhandledExceptionProblemDetails : ProblemDetails
    {
        public UnhandledExceptionProblemDetails(IStringLocalizer stringLocalizer)
        {
            Type = ProblemDetailsTypes.UNHANDLED_EXCEPTION;
            Title = "Unhandled Exception";
            // Detail = "Something happende. Try Again Later.";
            Detail = stringLocalizer["UnhandledException"].Value;
            Status = StatusCodes.Status500InternalServerError;
        }
    }
}