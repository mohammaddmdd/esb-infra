using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.SabteAhval.InquiryPersonByNidBirthDate.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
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
