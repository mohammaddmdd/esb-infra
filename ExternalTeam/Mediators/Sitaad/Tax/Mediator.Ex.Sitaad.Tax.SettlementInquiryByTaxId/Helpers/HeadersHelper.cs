using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Helpers
{
    /// <summary>
    /// Helper class for managing HTTP headers in DispatcherMessage format.
    /// </summary>
    public static class HeadersHelper
    {
        /// <summary>
        /// Adds or updates multiple headers in the DispatcherMessage.RequestHeaders dictionary.
        /// </summary>
        /// <param name="dispatcherMessage">The DispatcherMessage containing RequestHeaders.</param>
        /// <param name="keyValues">Dictionary of header key-value pairs to add/update.</param>
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            if (dispatcherMessage == null || keyValues == null) return;
            foreach (var kvp in keyValues)
            {
                AddHeader(dispatcherMessage, kvp.Key, kvp.Value);
            }
        }

        /// <summary>
        /// Adds or updates a single header in the DispatcherMessage.RequestHeaders dictionary.
        /// </summary>
        /// <param name="dispatcherMessage">The DispatcherMessage containing RequestHeaders.</param>
        /// <param name="headerKey">Header key.</param>
        /// <param name="headerValue">Header value.</param>
        public static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (dispatcherMessage == null || string.IsNullOrWhiteSpace(headerKey)) return;
            var header = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrWhiteSpace(header))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[header] = new string[] { headerValue };
        }

        /// <summary>
        /// Retrieves a header value by key (case-insensitive) from DispatcherMessage.RequestHeaders.
        /// </summary>
        /// <param name="dispatcherMessage">The DispatcherMessage containing RequestHeaders.</param>
        /// <param name="headerKey">Header key to retrieve.</param>
        /// <returns>The header value if found; otherwise, null.</returns>
        public static string GetHeader(DispatcherMessage dispatcherMessage, string headerKey)
        {
            if (dispatcherMessage == null || string.IsNullOrWhiteSpace(headerKey)) return null;
            var header = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));
            if (header != null && dispatcherMessage.RequestHeaders.TryGetValue(header, out var values) && values != null && values.Length > 0)
                return values[0];
            return null;
        }
    }
}
