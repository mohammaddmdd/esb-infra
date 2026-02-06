namespace ServiceBus.ApiGateway.BTM.JobBases
{
    public interface IJobOptions
    {
        bool JobEnabled { get; set; }
        string JobName { get; set; }
    }
}
