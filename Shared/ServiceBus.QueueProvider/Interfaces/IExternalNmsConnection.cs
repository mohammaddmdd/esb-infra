//using System;
//using System.Collections.Concurrent;
//using Apache.NMS;
//using Microsoft.Extensions.Logging;
//using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;

//namespace ServiceBus.QueueProvider.Interfaces
//{
//    public interface IExternalNmsConnection
//    {
//        string QueueName { get; set; }
//        string ProducerConnectionName { get; set; }
//        IConnection ProduerConnection { get; set; }
//        IConnectionFactory ConnectionFactory { get; set; }
//        ConcurrentDictionary<string, IConnection> ConsumerConnections { get; set; }
//        //ConcurrentDictionary<string, IConnectionFactory> ConnectionFactorys { get; set; }
//        ConcurrentDictionary<string, Lazy<INmsConsumer>> Consumers { get; set; }
//        Lazy<INmsProducer> Producer { get; set; }
//        DateTime? CreateTime { get; set; }
//        IExternalNmsFactory GetOrAddNmsFactory(IQueueSendExternalMessage model, IActiveMqDynamicHandler activeMqHandler, ILogger logger);
//    }
//}
