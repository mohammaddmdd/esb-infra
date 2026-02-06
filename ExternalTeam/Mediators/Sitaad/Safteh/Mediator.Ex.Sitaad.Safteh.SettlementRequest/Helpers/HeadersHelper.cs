using System;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Safteh.SettlementRequest.Helpers
{
    public static class HeadersHelper
    {
        // Adds or updates headers in the DispatcherMessage's RequestHeaders dictionary
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            if (dispatcherMessage == null || keyValues == null) return;
            foreach (var kvp in keyValues)
            {
                AddHeader(dispatcherMessage, kvp.Key, kvp.Value);
            }
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (dispatcherMessage == null || string.IsNullOrWhiteSpace(headerKey)) return;
            var existingKey = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrWhiteSpace(existingKey))
            {
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            }
            else
            {
                dispatcherMessage.RequestHeaders[existingKey] = new string[] { headerValue };
            }
        }
    }
}