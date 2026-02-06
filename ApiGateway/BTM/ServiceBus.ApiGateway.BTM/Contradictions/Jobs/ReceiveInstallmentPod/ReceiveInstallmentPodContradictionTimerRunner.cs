using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.ReceiveInstallmentPod
{
    public class ReceiveInstallmentPodContradictionTimerRunner : TimerRunner<ReceiveInstallmentPodContradictionJobOptions>
    {
        public ReceiveInstallmentPodContradictionTimerRunner(ILogger<ReceiveInstallmentPodContradictionTimerRunner> logger, ISingleThreadProcessor<ReceiveInstallmentPodContradictionJobOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}