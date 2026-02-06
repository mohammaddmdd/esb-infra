using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using ServiceBus.Exceptions;

namespace ServiceBus.Dashboard.Api.Problems
{
    public class EntityNotFoundProblemDetails : EntityProblemDetails
    {
        public EntityNotFoundProblemDetails(IStringLocalizer stringLocalizer, EntityNotFoundException ex)
            : base(ex.EntityId, ex.EntityName)
        {
            Type = ProblemDetailsTypes.ENTITY_EXCEPTION;
            Title = "Entity Bad Request";
            Detail = string.IsNullOrEmpty(ex.UserMessage) ? stringLocalizer["EntityNotFound"] : ex.UserMessage;
            Status = StatusCodes.Status400BadRequest;
        }
    }
}