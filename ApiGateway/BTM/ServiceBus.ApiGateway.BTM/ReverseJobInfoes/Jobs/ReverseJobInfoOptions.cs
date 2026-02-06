using ServiceBus.ApiGateway.BTM.JobBases;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Jobs
{
    public class ReverseJobInfoOptions : IJobOptions
    {
        public bool JobEnabled { get; set; }
        public string JobName { get; set; }
        public int MaxTryCount { get; set; }
        public int MaxReversePerRunningJob { get; set; }
        public int IntervalCoefficient { get; set; }
        public int Interval { get; set; }
        public int DatabaseAdditionalDelayTime { get; set; }
        public int Timeout { get; set; } = 60_000;
	}
}