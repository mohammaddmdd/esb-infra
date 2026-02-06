//using Microsoft.Extensions.Logging;
//using ServiceBus.QueueProvider.Interfaces;
//using Microsoft.Extensions.Options;
//using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
//using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.ReverseJobExceptionListeners;

//namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.ListenerBuilders
//{
//    public class ReverseJobExceptionManagerService : ListenerBuilder<ReverseJobExceptionListener>
//    {
//        public ReverseJobExceptionManagerService(ILogger<ReverseJobExceptionManagerService> logger, IActiveMqListenToQueue listenToQueue,
//                                                 IOptions<Configs.Options> options, IMessageListener<ReverseJobExceptionListener> messageListener)
//            : base(logger,
//                  listenToQueue,
//                  messageListener,
//                  new ListenerConfiguration
//                  {
//                      AcknowledgementMode = options.Value.Queues.ReverseJobExceptions.AcknowledgementMode,
//                      ConcurrentConsumers = options.Value.Queues.ReverseJobExceptions.ConcurrentConsumers,
//                      Destination = options.Value.Queues.ReverseJobExceptions.ListenQueueName,
//                      ServiceName = "reverseJobEx",
//                      ConnectionUri = options.Value.QueueConfiguration.ConnectionUri,
//                      QueuePassWord = options.Value.QueueConfiguration.QueuePassWord,
//                      QueueUserName = options.Value.QueueConfiguration.QueueUserName,
//                      IsQueueEnable = options.Value.QueueConfiguration.IsQueueEnable
//                  }) { }
//    }
//}
