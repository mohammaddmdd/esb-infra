using IBMProxy.JobBases.SingleThreadProcessors;
using IBMProxy.JobBases.Timer;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace IBMProxy.Jobs.Core
{
	public class CoreTimerRunner : TimerRunner<CoreJobOptions>
    {
        public CoreTimerRunner(ILogger<CoreTimerRunner> logger, ISingleThreadProcessor<CoreJobOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}