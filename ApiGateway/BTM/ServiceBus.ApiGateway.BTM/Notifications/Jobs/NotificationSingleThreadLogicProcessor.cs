using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public class NotificationSingleThreadLogicProcessor : SingleThreadProcessor<NotificationOptions>
    {
        public NotificationSingleThreadLogicProcessor(IServiceProvider services, ILogger<NotificationSingleThreadLogicProcessor> logger, Options options)
           : base(services, logger)
        {
            ServiceOptions = new NotificationOptions
            {
                MaxTryCount = options.Job.Notification.MaxTryCount,
                MaxNotifPerRunningJob = options.Job.Notification.MaxNotifPerRunningJob,
                JobEnabled = options.Job.Notification.Enabled,
                JobName = NotificationJob.JobName,
                SymmetricKey = options.Esb.SymmetricKey,
                IntervalCoefficient = options.Job.Notification.IntervalCoefficient,
                Interval = options.Job.Notification.Interval,
                DatabaseAdditionalDelayTime = options.Job.Notification.DatabaseAdditionalDelayTime
            };

            JobName = NotificationJob.JobName;
        }

        //public override string JobName { get; }
    }
}