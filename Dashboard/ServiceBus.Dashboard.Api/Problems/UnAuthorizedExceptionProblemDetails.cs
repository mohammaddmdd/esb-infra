using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceBus.Dashboard.Core.Business.Exceptions;

namespace ServiceBus.Dashboard.Api.Problems
{
    public class UnAuthorizedExceptionProblemDetails : ProblemDetails
    {
        public UnAuthorizedExceptionProblemDetails(UnAuthorizedException ex)
        {
            Type = ProblemDetailsTypes.UNAUTHORIZED_EXCEPTION;
            Title = "UnAuthorized Exception";
            Detail = ex.UserMessage;
            Status = ex.IsForbiden ? StatusCodes.Status403Forbidden : StatusCodes.Status401Unauthorized;
        }
    }
}
