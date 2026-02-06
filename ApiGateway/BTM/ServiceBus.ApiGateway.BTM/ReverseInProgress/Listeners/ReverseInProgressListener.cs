using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using System;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.ReverseInProgress.Listeners
{
	public class ReverseInProgressListener : ListenerWithAcknowlegConfig<ReverseInProgressListener, ReverseInProgressTransaction>
	{
		public ReverseInProgressListener(ILogger<ReverseInProgressListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
			   : base(logger, options.Queues.ReverseInProgress.SendAckBeforeProcess, "ReverseInProgressListener", serviceProvider,
				 options.Queues.ReverseInProgress.MaxIncomingRequestCount,
				 options.Queues.ReverseInProgress.MaxIncomingRequestCheckingInterval ,nodeControlManager)
		{ }
	}
}
