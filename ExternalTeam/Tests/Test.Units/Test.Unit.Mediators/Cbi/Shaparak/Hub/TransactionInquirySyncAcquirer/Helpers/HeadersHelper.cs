using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Helpers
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
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
