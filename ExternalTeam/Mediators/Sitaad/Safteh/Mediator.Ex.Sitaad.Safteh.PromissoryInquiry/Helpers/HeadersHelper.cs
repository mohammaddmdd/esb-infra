using System;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryInquiry.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            if (dispatcherMessage == null || keyValues == null)
                return;
            foreach (var kvp in keyValues)
                AddHeader(dispatcherMessage, kvp.Key, kvp.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            var headers = dispatcherMessage.RequestHeaders;
            var existingKey = headers.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));
            if (string.IsNullOrWhiteSpace(existingKey))
                headers.Add(headerKey, new string[] { headerValue });
            else
                headers[headerKey] = new string[] { headerValue };
        }
    }
}
