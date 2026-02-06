using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IAMQueueExceptionFactory
    {
        EntityNotFoundException AMQueueNotFound(Guid aMQueueId);
        InvalidDeleteEntityException InvalidAMQueueDelete(Guid aMQueueId, Exception ex);
        EntityException DuplicateAMQueue(AMQueue aMQueue);
        Exception InsertAMQueueError(string key, Guid id, string innerException);
        EntityException InvalidConcurrentConsumerCount(int concurrentConsumerCount);

        EntityException InvalidMaxIncomingRequestCount(int maxIncomingRequestCount);
        EntityException InvalidMaxIncomingRequestCheckingInterval(int maxIncomingRequestCheckingInterval);
        EntityException InvalidMaxCount(int maxCount);
        EntityException InvalidMaxTime(int maxTime);
    }
}
