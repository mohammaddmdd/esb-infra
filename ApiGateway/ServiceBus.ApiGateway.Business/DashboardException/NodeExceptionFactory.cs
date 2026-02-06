using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.DashboardException
{

    public class NodeExceptionFactory : INodeExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public NodeExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public EntityException DuplicateNode(string name)
        {
            return new EntityException("Duplicate Node", _stringLocalizer["DuplicateValue", name], typeof(Node));

        }

        public InvalidDeleteEntityException InvalidNodeDelete(int NodeId, Exception ex)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", ex.Message], typeof(Node), NodeId.ToString());

        }

        public EntityNotFoundException NodeNotFound(int NodeId)
        {
            return new EntityNotFoundException(typeof(Node), NodeId.ToString());
        }

        public Exception InsertNodeError(string key, int id, string innerException)
        {
            throw new EntityException("Insert Or Update Node Error", _stringLocalizer["InsertOrUpdateError", "نود ", key], typeof(Node), id.ToString(), innerException);
        }

        public EntityNotFoundException AMqueueNodeNotFound(int NodeId, Guid amQueueId)
        {
            return new EntityNotFoundException(typeof(AMQueueNode), $"NodeId:{NodeId}-AmQueueId:{amQueueId}");
        }

        public EntityException DuplicateAMqueueNode(int NodeId, Guid amQueueId)
        {
            return new EntityException("Duplicate AMqueueNode", _stringLocalizer["DuplicateValue", NodeId], typeof(AMQueueNode));
        }

        public InvalidDeleteEntityException InvalidAMQueueNodeDelete(int NodeId, Guid amQueueId, Exception ex)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDelete", ex.Message], typeof(AMQueueNode), $"NodeId:{NodeId}-AmQueueId:{amQueueId}");
        }

        public Exception InsertAMQueueNodeError(int NodeId, Guid amQueueId, string innerException)
        {
            throw new EntityException("Insert AMqueueNode Error", _stringLocalizer["InsertOrUpdateError", "نود ", NodeId], typeof(AMQueueNode), $"NodeId:{NodeId}-AmQueueId:{amQueueId}", innerException);
        }
    }
}