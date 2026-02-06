using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Jobs
{
    public class ReverseJobInfoTimerRunner : TimerRunner<ReverseJobInfoOptions>
    {
        public ReverseJobInfoTimerRunner(ILogger<ReverseJobInfoTimerRunner> logger, ISingleThreadProcessor<ReverseJobInfoOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }

}
