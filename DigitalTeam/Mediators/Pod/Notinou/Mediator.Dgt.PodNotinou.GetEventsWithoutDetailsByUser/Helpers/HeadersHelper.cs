using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            foreach (var item in headersDictionary)
                AddHeader(dispatcherMessage, item.Key, item.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (headerValue is null)
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                    dispatcherMessage.RequestHeaders.Remove(headerKey);
            }
            else
            {
                if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                    dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
                else
                    dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
            }
        }
    }
}