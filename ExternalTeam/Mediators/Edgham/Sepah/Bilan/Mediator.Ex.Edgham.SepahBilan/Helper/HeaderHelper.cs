using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Edgham.SepahBilan.Helper
{
    public static class HeaderHelper
    {
        public static void AddOutputRequestHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
        }

        public static void RemoveRequestHeaderByKey(DispatcherMessage dispatcherMessage, List<string> headerKeys)
        {
            foreach (var headerKey in headerKeys.Where(headerKey => dispatcherMessage.RequestHeaders.ContainsKey(headerKey)))
                dispatcherMessage.RequestHeaders.Remove(headerKey);
        }
    }
}
