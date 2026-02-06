using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Helpers
{
    internal static class HeadersHelper
    {
        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
            else
                dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
        }

        public static void AddHeaders(Dictionary<string, string> keyValues, DispatcherMessage dispatcherMessage)
        {
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
        }
    }
}