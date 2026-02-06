using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using Spring.Messaging.Nms.Core;
using System;
using System.Collections.Concurrent;

namespace ServiceBus.QueueProvider.Interfaces
{
    public interface IActiveMqEsbResponseCommon : IExceptionListener

    {
        IMessageConsumer ResponseConsumer { get; }
        ISession SessionResponse { get; }


        ConcurrentDictionary<string, IAsyncMessageHelper> ResponseBuffer { get; set; }
        bool AutoStartup { set; }
        bool IsRunning { get; }
        bool Active { get; }
        string ClientId { set; get; }
        AcknowledgementMode AckMode { set; }
        IExceptionListener ExceptionListener { get; set; }
        TimeSpan RecoveryInterval { set; }
        TimeSpan MaxRecoveryTime { set; }
        TimeSpan RequestInsertWaitTime { set; }
        int WaitOnExceptionRecoveryTime { set; }
        bool IsUseMemoryCache { set; }
        IMemoryCache MemoryCache { set; }
        void Initialize(IConnectionFactory connectionFactory);
        void OnException(Exception exception);
        void Shutdown();
    }
}
