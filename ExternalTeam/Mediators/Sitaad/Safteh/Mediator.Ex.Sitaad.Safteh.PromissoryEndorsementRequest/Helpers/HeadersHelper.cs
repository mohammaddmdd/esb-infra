using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryEndorsementRequest.Helpers
{
    /// <summary>
    /// Manages HTTP header operations for requests to external services.
    /// </summary>
    public static class HeadersHelper
    {
        /// <summary>
        /// Adds or updates headers in the DispatcherMessage from a key-value dictionary.
        /// </summary>
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
        }

        /// <summary>
        /// Adds or updates a single header in the DispatcherMessage.
        /// </summary>
        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            var header = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(header))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[header] = new string[] { headerValue };
        }
    }
}
