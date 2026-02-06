using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public class NotificationJob : Job<NotificationJob, NotificationOptions>, INodeJob
    {
        public new const string JobName = "NotifySrv";
        public NotificationJob(ILogger<Job<NotificationJob, NotificationOptions>> logger,
            ITimerRunner<NotificationOptions> timerProcessRunner, Options options)
            : base(logger,
                  timerProcessRunner,
                  JobName,
                  options.Job.Notification.StartTime,
                  options.Job.Notification.Interval) { }
       
    }
}
