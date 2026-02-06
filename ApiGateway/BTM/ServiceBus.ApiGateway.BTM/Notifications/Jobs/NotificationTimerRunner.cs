using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public class NotificationTimerRunner : TimerRunner<NotificationOptions>
    {
        public NotificationTimerRunner(ILogger<NotificationTimerRunner> logger, ISingleThreadProcessor<NotificationOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
            : base(logger, singleThreadProcessor, nodeControlManager) { }
    }
}
