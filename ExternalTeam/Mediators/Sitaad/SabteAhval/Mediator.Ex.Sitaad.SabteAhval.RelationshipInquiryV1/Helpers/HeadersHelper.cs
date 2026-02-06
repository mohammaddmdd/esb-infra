using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            var header = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(header))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[header] = new string[] { headerValue };
        }
        public static void AddResponseHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            foreach (var item in headersDictionary)
                AddResponseHeader(dispatcherMessage, item.Key, item.Value);
        }

        private static void AddResponseHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            dispatcherMessage.ResponseHeaders = dispatcherMessage.ResponseHeaders is null ? new Dictionary<string, string[]>() : dispatcherMessage.ResponseHeaders;

            if (!dispatcherMessage.ResponseHeaders.Any(x => x.Key.Equals(headerKey, StringComparison.OrdinalIgnoreCase)))
                dispatcherMessage.ResponseHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.ResponseHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
