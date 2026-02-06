using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public class AsyncReqTimerRunner : TimerRunner<AsyncReqOptions>
    {
        public AsyncReqTimerRunner(ILogger<AsyncReqTimerRunner> logger, ISingleThreadProcessor<AsyncReqOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}
