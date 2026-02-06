using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Ard.Jobs
{
    public class ArdTimerRunner : TimerRunner<ArdJobOptions>
    {
        public ArdTimerRunner(ILogger<ArdTimerRunner> logger, ISingleThreadProcessor<ArdJobOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}