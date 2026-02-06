using IBMProxy.JobBases.SingleThreadProcessors;
using IBMProxy.JobBases.Timer;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace IBMProxy.Jobs.ESB
{
	public class ESBTimerRunner : TimerRunner<ESBJobOptions>
    {
        public ESBTimerRunner(ILogger<ESBTimerRunner> logger, ISingleThreadProcessor<ESBJobOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}