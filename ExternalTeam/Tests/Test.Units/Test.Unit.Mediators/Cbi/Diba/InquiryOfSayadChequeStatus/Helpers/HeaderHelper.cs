using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Helpers
{
    internal class HeaderHelper
    {
        public static void AddHeaderToRequest(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (dispatcherMessage.ResponseHeaders == null)
                dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
        }

        public static void AddHeaderToResponse(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (dispatcherMessage.ResponseHeaders == null)
                dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            if (!dispatcherMessage.ResponseHeaders.ContainsKey(headerKey))
                dispatcherMessage.ResponseHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.ResponseHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
