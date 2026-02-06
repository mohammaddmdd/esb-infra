using Core.Paya.ProcessManagerService.Models;
using ServiceBus.QueueProvider.Models;
using Core.Paya.ProcessManagerService.Handler.Services;

namespace Core.Paya.ProcessManagerService.Interfaces
{
    public interface IActionStrategy
    {
        Task<QueueMessage> CreateQueueRequest(DispatcherMessage dispatcherMessage);
    }
}
