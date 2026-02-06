using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Sana
{
    public static class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            foreach (var item in headersDictionary)
            {
                AddHeader(dispatcherMessage, item.Key, item.Value);
            }
        }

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
