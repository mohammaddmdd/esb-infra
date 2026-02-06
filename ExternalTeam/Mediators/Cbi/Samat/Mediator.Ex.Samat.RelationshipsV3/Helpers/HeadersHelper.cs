using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Samat.RelationshipsV3.Helpers
{
    public class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            foreach (var item in headersDictionary)
                AddHeader(dispatcherMessage, item.Key, item.Value);
        }

        public static void AddResponseHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            foreach (var item in headersDictionary)
                AddResponseHeader(dispatcherMessage, item.Key, item.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
        }

        private static void AddResponseHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            dispatcherMessage.ResponseHeaders = dispatcherMessage.ResponseHeaders is null ? new Dictionary<string, string[]>(): dispatcherMessage.ResponseHeaders;

            if (!dispatcherMessage.ResponseHeaders.Any(x => x.Key.Equals(headerKey, StringComparison.OrdinalIgnoreCase)))
                dispatcherMessage.ResponseHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.ResponseHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
