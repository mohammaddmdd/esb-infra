using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.PodPayaTransfer
{
    public class PodPayaTransferContradictionTimerRunner : TimerRunner<PodPayaTransferContradictionJobOptions>
    {
        public PodPayaTransferContradictionTimerRunner(ILogger<PodPayaTransferContradictionTimerRunner> logger, ISingleThreadProcessor<PodPayaTransferContradictionJobOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}