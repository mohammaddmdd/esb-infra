using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors
{
    public interface ISingleThreadProcessor<T> where T : IJobOptions
    {
        Task Process(object state);
        string JobName { get; }
    }
}