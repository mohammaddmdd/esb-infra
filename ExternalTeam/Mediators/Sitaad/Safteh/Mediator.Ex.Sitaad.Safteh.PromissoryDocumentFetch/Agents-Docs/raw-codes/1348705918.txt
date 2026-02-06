using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryDocumentFetch.Helpers
{
    public static class HeadersHelper
    {
        /// <summary>
        /// Adds or updates headers in the DispatcherMessage's RequestHeaders dictionary.
        /// </summary>
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            if (dispatcherMessage == null || keyValues == null) return;
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (dispatcherMessage == null || string.IsNullOrWhiteSpace(headerKey)) return;
            var header = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(header))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[header] = new string[] { headerValue };
        }
    }
}
