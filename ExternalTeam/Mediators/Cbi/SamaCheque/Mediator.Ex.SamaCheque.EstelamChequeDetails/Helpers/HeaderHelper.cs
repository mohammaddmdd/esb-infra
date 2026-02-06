using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.SamaCheque.EstelamChequeDetails.Helpers
{
    public static class HeaderHelper
    {
        public static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestResponse.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestResponse.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestResponse.RequestHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
