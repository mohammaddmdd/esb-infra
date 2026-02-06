using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Satna
{
    public class SatnaContradictionTimerRunner : TimerRunner<SatnaContradictionJobOptions>
    {
        public SatnaContradictionTimerRunner(ILogger<SatnaContradictionTimerRunner> logger, ISingleThreadProcessor<SatnaContradictionJobOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}
