using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.Ex.Mana.CardEnrollment.Helpers
{
    public static class HeaderHelper
    {             
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
        }

        public static void RemoveHeaders(DispatcherMessage dispatcherMessage, List<string> headers)
        {
            foreach (var obj in headers)
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey(obj))
                    dispatcherMessage.RequestHeaders.Remove(obj);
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
