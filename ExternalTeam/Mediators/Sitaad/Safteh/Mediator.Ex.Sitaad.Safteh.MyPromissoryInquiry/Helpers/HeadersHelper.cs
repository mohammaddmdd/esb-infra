using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var kvp in keyValues)
            {
                AddHeader(dispatcherMessage, kvp.Key, kvp.Value);
            }
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            var existingKey = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrWhiteSpace(existingKey))
            {
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            }
            else
            {
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
            }
        }
    }
}
