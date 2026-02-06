using ServiceBus.QueueProvider.Models;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider.Interfaces
{
    public interface IActiveMqListenToQueue
    {
        Task<ContainerMessageListener> CreateListener(IActiveMqListener listener);
    }
}
