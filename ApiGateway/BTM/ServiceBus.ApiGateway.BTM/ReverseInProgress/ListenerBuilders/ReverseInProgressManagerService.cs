using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
using ServiceBus.QueueProvider.Interfaces;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ReverseInProgress.Listeners;

namespace ServiceBus.ApiGateway.BTM.ReverseInProgress.ListenerBuilders
{
	public class ReverseInProgressManagerService : ListenerBuilder<ReverseInProgressListener>
	{
		public ReverseInProgressManagerService(ILogger<ReverseInProgressManagerService> logger, IActiveMqListenToQueue listenToQueue,
							  Configs.Options options, IMessageListener<ReverseInProgressListener> messageListener)
		 : base(logger,
			   listenToQueue,
			   messageListener,
			   new ListenerConfiguration
			   {
				   AcknowledgementMode = options.Queues.ReverseInProgress.AcknowledgementMode,
				   ConcurrentConsumers = options.Queues.ReverseInProgress.ConcurrentConsumers,
				   Destination = options.Queues.ReverseInProgress.ListenQueueName,
				   ServiceName = "rvsPrgrs",
				   ConnectionUri = options.QueueConfiguration.ConnectionUri,
				   QueuePassWord = options.QueueConfiguration.QueuePassWord,
				   QueueUserName = options.QueueConfiguration.QueueUserName,
				   IsQueueEnable = options.QueueConfiguration.IsQueueEnable
			   })
		{ }
	}
}
