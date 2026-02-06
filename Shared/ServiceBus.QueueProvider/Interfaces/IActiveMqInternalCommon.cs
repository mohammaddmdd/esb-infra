using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.QueueProvider.Models;
using Spring.Messaging.Nms.Core;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.QueueProvider.Interfaces
{
    public interface IActiveMqInternalCommon : IExceptionListener
    {
        (IMessageProducer, ISession) GetMessageProducersAndSession(QueueExecutorZone queueName);
    
        //IMessageProducer ProducerDmz { get; }
        //IMessageProducer ProducerTransactions { get; }
        //IMessageProducer ProducerMz { get; }
        IMessageProducer ProducerReply { get; }
        //IMessageProducer ProducerProxyException { get; }
        //IMessageProducer ProducerBtmException { get; }
        //IMessageProducer ProducerReverseTransactions { get; }

        IMessageProducer ProducerNotification { get; }
        IMessageProducer ProducerNotificationException { get; }
        IMessageProducer ProducerNotificationExceptionPool { get; }

        IMessageProducer ProducerArd { get; }
        IMessageProducer ProducerArdException { get; }
        IMessageProducer ProducerArdExceptionPool { get; }

        IMessageProducer ProducerReverseJob { get; }
        IMessageProducer ProducerReverseJobException { get; }
        IMessageProducer ProducerReverseJobExceptionPool { get; }


        //IMessageProducer ProducerEndpointLogs { get; }


        //IMessageProducer ProducerBtmExceptionPool { get; }
        //IMessageProducer ProducerEsbAsyncRequest { get; }
        IMessageConsumer ResponseConsumer { get; }
        ITemporaryQueue TempQueue { get; }
        //ISession SessionTransactions { get; }
        //ISession SessionDmz { get; }
        //ISession SessionMz { get; }
        ISession SessionReply { get; }
        //ISession SessionProxyException { get; }
        //ISession SessionBtmException { get; }
        //ISession SessionBtmExceptionPool { get; }
        //ISession SessionEsbAsyncRequest { get; }
        //ISession SessionReverseTransactions { get; }

        ISession SessionNotification { get; }
        ISession SessionNotificationException { get; }
        ISession SessionNotificationExceptionPool { get; }

        ISession SessionArd { get; }
        ISession SessionArdException { get; }
        ISession SessionArdExceptionPool { get; }

        ISession SessionReverseJob { get; }
        ISession SessionReverseJobException { get; }
        ISession SessionReverseJobExceptionPool { get; }

        //ISession SessionEndpointLogs { get; }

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
