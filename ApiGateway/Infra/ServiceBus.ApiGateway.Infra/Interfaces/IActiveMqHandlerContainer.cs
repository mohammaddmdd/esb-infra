using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Infra.Interfaces
{
    public interface IActiveMqHandlerContainer
    {
        ConcurrentDictionary<string, IncomingQueueHandlerWrapper> IncomingQueueHandlers { get; }
        (Guid,bool) AddQueue(AMQueue aMQueue);

        void Delete(List<string> deletedItems);
        void AddConfigBaseDlq();
    }
}
