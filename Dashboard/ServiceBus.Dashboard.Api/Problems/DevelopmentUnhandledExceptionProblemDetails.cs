using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System;

namespace ServiceBus.Dashboard.Api.Problems
{
    public class DevelopmentUnhandledExceptionProblemDetails : ProblemDetails
    {
        public DevelopmentUnhandledExceptionProblemDetails(IStringLocalizer stringLocalizer,Exception exception)
        {
            Type = ProblemDetailsTypes.DEVELOPMENT_UNHANDLED_EXCEPTION;
            Title = $"An Exception of type {exception.GetType()} was thrown";
            Detail = exception.Message;
            Status = StatusCodes.Status500InternalServerError;

            StackTrace = exception.StackTrace;
        }

        public string StackTrace { get; set; }
    }
}