using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.GrouPaymentJobs.Jobs
{
    public class GroupPaymentTimerRunner : TimerRunner<GroupPaymentJobOptions>
    {
        public GroupPaymentTimerRunner(ILogger<GroupPaymentTimerRunner> logger, ISingleThreadProcessor<GroupPaymentJobOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}
