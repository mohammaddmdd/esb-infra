using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Gomrok.WS96.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, IDictionary<string, string> headers)
        {
            if (dispatcherMessage == null || headers == null)
                return;

            if (dispatcherMessage.RequestHeaders == null)
                dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            foreach (var kvp in headers)
            {
                AddHeader(dispatcherMessage, kvp.Key, kvp.Value);
            }
        }

        public static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (dispatcherMessage == null || string.IsNullOrWhiteSpace(headerKey) || string.IsNullOrWhiteSpace(headerValue))
                return;

            if (string.IsNullOrWhiteSpace(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };

        }
    }
}
