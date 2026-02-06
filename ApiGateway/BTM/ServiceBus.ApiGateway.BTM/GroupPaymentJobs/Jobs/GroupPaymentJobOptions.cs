using ServiceBus.ApiGateway.BTM.JobBases;

namespace ServiceBus.ApiGateway.BTM.GrouPaymentJobs.Jobs
{
    public class GroupPaymentJobOptions : IJobOptions
    {
        public bool JobEnabled { get; set; }
        public string JobName { get; set; }
        public int Interval { get; set; }
    }
}
