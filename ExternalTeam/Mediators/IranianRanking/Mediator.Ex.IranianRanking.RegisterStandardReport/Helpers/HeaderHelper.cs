using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.IranianRanking.RegisterStandardReport.Helpers
{
    public static class HeaderHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var keyValue in keyValues)
                AddHeader(dispatcherMessage, keyValue.Key, keyValue.Value);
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
