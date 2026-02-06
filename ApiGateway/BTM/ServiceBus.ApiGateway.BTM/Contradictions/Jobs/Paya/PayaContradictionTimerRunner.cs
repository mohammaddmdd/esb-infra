using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Paya
{
    public class PayaContradictionTimerRunner : TimerRunner<PayaContradictionJobOptions>
    {
        public PayaContradictionTimerRunner(ILogger<PayaContradictionTimerRunner> logger, ISingleThreadProcessor<PayaContradictionJobOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}
