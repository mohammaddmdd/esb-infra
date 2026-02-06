using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using System;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Wallet.Transfer
{
    public class TransferWalletListener : ListenerWithAcknowlegConfig<TransferWalletListener, TransferWalletMessage>
    {
        public TransferWalletListener(ILogger<TransferWalletListener> logger,
                  IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
              : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "TransferWalletListener", serviceProvider,
                    options.Queues.Notifications.MaxIncomingRequestCount,
                    options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }
    }
}
