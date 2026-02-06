using System;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.SabteAsnad.InquirySpecialByNationalCode.Helpers
{
    public static class HeaderHelper
    {
        public static void AddAuthHeader(DispatcherMessage dispatcherMessage, string auth)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };
        }

        public static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
