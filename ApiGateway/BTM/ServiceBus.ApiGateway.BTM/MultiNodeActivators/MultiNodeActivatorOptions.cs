using ServiceBus.ApiGateway.BTM.JobBases;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators
{
    public class MultiNodeActivatorOptions : IJobOptions
    {
        public bool JobEnabled { get; set; }
        public string JobName { get; set; }
    }
}
