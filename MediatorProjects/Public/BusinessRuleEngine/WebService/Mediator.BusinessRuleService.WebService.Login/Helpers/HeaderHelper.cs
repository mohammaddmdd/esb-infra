using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.BusinessRule.WebService.Login.Helpers
{
    public static class HeaderHelper
    {
        public static void Add(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
        }
    }
}
