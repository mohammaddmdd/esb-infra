using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Fraud.General.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeader(IDispatcherMessage dispatcherMessage, string fdmActor)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("FdmActor"))
            {
                dispatcherMessage.RequestHeaders.Add("FdmActor", [fdmActor]);
            }
            else
            {
                dispatcherMessage.RequestHeaders["FdmActor"] = [fdmActor];
            }
        }
    }
}
