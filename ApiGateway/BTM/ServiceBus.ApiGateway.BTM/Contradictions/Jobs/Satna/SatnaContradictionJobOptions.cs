using ServiceBus.ApiGateway.BTM.JobBases;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.Satna
{
    public class SatnaContradictionJobOptions : IJobOptions
    {
        public bool JobEnabled { get; set; }
        public string JobName { get; set; }
        public int Interval { get; set; }
    }
}
