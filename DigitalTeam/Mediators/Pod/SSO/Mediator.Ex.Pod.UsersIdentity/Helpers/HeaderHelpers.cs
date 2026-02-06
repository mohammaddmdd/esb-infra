using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.UsersIdentity.Helpers
{
    internal class HeaderHelpers
    {
        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (headerValue is null)
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                    dispatcherMessage.RequestHeaders.Remove(headerKey);
            }
            else
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                    dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
                else
                    dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
            }
        }

        public static void AddHeaders(Dictionary<string, string> keyValues, DispatcherMessage dispatcherMessage)
        {
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
        }
    }
}