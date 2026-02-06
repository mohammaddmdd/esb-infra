using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IActiveMQExternalHandler
    {
        bool SendToQueueSync(IQueueSendExternalMessage model, SmallExternalRequestModel smallModel = null);
        bool SendToQueueAsync(IQueueSendExternalMessage model);
        Task SendFaileResponse(IQueueSendExternalMessage message, SmallExternalRequestModel smallModel = null);
    }
}
