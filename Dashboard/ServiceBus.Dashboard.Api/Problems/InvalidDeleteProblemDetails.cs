using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using ServiceBus.Exceptions;

namespace ServiceBus.Dashboard.Api.Problems
{
    public class InvalidDeleteProblemDetails : EntityProblemDetails
    {
        public InvalidDeleteProblemDetails(IStringLocalizer stringLocalizer, InvalidDeleteEntityException ex)
            : base(ex.EntityId, ex.EntityName)
        {
            Type = ProblemDetailsTypes.INVALID_DELETE;
            Title = "Invalid Delete";
            Detail =string.IsNullOrEmpty(ex.UserMessage) ? stringLocalizer["InvalidDelete"] : ex.UserMessage;
            Status = StatusCodes.Status409Conflict;
        }
    }
}