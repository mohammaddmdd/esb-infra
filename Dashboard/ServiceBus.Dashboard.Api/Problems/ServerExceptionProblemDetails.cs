using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceBus.Dashboard.Core.Business.Exceptions;

namespace ServiceBus.Dashboard.Api.Problems
{
    public class ServerExceptionProblemDetails : ProblemDetails
    {
        public ServerExceptionProblemDetails(ServerException ex)
        {
            Type = ProblemDetailsTypes.SERVER_EXCEPTION;
            Title = "Server Exception";
            Detail = ex.UserMessage;
            Status = StatusCodes.Status500InternalServerError;
        }
    }
}
