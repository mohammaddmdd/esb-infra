using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment
{
    public interface INodeJob
    {
        Task StartAsync(CancellationToken cancellationToken);

        Task StopAsync(CancellationToken cancellationToken);
    }
}
