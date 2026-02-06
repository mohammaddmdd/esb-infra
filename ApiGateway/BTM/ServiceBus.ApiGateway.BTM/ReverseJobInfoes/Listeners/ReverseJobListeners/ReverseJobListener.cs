using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using System;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.ReverseJobListeners
{
    public class ReverseJobListener : ListenerWithAcknowlegConfig<ReverseJobListener, ReverseJobMessage>
    {
        public ReverseJobListener(ILogger<ReverseJobListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager) 
            : base(logger, options.Queues.ReverseJobs.SendAckBeforeProcess, "ReverseJobListener", serviceProvider,
                  options.Queues.ReverseJobs.MaxIncomingRequestCount,
                  options.Queues.ReverseJobs.MaxIncomingRequestCheckingInterval, nodeControlManager) { }
    }
}
