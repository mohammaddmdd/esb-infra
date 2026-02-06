using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators
{
    public class MultiNodeActivatoionTimerRunner : TimerRunner<MultiNodeActivatorOptions>
    {
        public MultiNodeActivatoionTimerRunner(ILogger<MultiNodeActivatoionTimerRunner> logger, ISingleThreadProcessor<MultiNodeActivatorOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}
