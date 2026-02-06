using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.PodIpg.HandShake.Helpers
{
    public static class HeaderHelper
    {
        public static void AddOrUpdate(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
        }
    }
}