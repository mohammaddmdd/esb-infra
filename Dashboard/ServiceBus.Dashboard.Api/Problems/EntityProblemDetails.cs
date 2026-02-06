using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ServiceBus.Dashboard.Api.Problems
{
    public class EntityProblemDetails : ProblemDetails
    {
        protected EntityProblemDetails(string entityId, string entityName)
        {
            EntityId = entityId;
            EntityName = entityName;
        }

        public string EntityId { get; set; }
        public string EntityName { get; set; }

        public EntityProblemDetails(ServiceBus.Exceptions.EntityException ex)
           : this(ex.EntityId, ex.EntityName)
        {
            Type = ProblemDetailsTypes.ENTITY_EXCEPTION;
            Title = "Entity is not valid";
            Detail = ex.UserMessage;
            //  Status = StatusCodes.Status404NotFound;
            Status = StatusCodes.Status400BadRequest;
        }
    }
}