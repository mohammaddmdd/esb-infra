using System;
using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.QueueProvider.Models;

namespace ServiceBus.QueueProvider.Interfaces
{
    public interface IActiveMqExternalCommon
    {
        ConcurrentDictionary<string, Lazy<ExternalNmsConnection>> Connections { get; set; }
        (ExternalNmsConnection Connection, IExternalNmsFactory nmsFactory) GetFactory(IQueueSendExternalMessage model, IMemoryCache memoryCache, SmallExternalRequestModel smallModel = null);
        void RemoveAndDisposeConnection(IQueueSendExternalMessage model);
        //bool RecoverConnection(IQueueSendExternalMessage model, ExternalNmsConnection modelConnection);
        //bool Shutdown(IQueueSendExternalMessage model, ExternalNmsConnection modelConnection);
    }
}
