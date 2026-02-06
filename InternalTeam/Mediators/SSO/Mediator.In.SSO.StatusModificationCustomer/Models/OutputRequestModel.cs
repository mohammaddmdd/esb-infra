using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.SSO.StatusModificationCustomer.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            dispatcherMessage.UrlEncodeParams = [
                new("userCode", inputRequest.CustomerNumber),
                new("newStatus", inputRequest.NewStatus)];
        }
    }
}
