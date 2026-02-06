using ServiceBus.ApiGateway.BTM.JobBases;

namespace ServiceBus.ApiGateway.BTM.Ard.Jobs
{
    public class ArdJobOptions : IJobOptions
    {
        public bool JobEnabled { get; set; }
        public string JobName { get; set; }
        public int MaximumCareTime { get; set; }
        public int IntervalCoefficient { get; set; }
        public int Interval { get; set; }
        public int DatabaseAdditionalDelayTime { get; set; }
        

    }
}