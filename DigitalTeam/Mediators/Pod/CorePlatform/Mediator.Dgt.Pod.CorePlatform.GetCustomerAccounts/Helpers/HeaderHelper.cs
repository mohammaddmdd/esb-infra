using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Dgt.PodDgt.GetCustomerAccounts.Helpers
{
    internal class HeaderHelpers
    {
        private static void Addheader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
        }
        public static void AddHeaders(Dictionary<string, string> keyValues, DispatcherMessage dispatcherMessage)
        {
            foreach (var obj in keyValues)
                Addheader(dispatcherMessage, obj.Key, obj.Value);
        }
    }
}
