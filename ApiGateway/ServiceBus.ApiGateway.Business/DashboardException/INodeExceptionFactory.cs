using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface INodeExceptionFactory
    {
        EntityNotFoundException NodeNotFound(int NodeId);
        InvalidDeleteEntityException InvalidNodeDelete(int NodeId, Exception ex);
        EntityException DuplicateNode(string key);
        Exception InsertNodeError(string key, int id, string innerException);
        EntityNotFoundException AMqueueNodeNotFound(int NodeId, Guid amQueueId);
        EntityException DuplicateAMqueueNode(int NodeId, Guid amQueueId);
        InvalidDeleteEntityException InvalidAMQueueNodeDelete(int NodeId, Guid amQueueId, Exception ex);
        Exception InsertAMQueueNodeError(int NodeId, Guid amQueueId, string innerException);



    }
}
