using ServiceBus.ApiGateway.BTM.JobBases;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public class NotificationOptions : IJobOptions
    {
        public int MaxTryCount { get; set; }
        public int MaxNotifPerRunningJob { get; set; }
        public bool JobEnabled { get; set; }
        public string JobName { get; set; }
        public string SymmetricKey { get; set; }
        public int IntervalCoefficient { get; set; }
        public int Interval { get; set; }
        public int DatabaseAdditionalDelayTime { get; set; }
    }
}