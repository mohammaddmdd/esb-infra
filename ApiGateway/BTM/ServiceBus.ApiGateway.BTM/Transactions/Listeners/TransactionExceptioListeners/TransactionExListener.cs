using Microsoft.Extensions.Logging;
using System;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionExceptioListeners
{
	public class TransactionExListener : ListenerWithAcknowlegConfig<TransactionExListener, BatchTransaction>
	{
		public TransactionExListener(ILogger<TransactionExListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
				: base(logger, options.Queues.TransactionExceptionInfo.SendAckBeforeProcess, "TransactionExListener", serviceProvider,
				  options.Queues.TransactionExceptionInfo.MaxIncomingRequestCount,
				  options.Queues.TransactionExceptionInfo.MaxIncomingRequestCheckingInterval, nodeControlManager)
		{ }
	}

}