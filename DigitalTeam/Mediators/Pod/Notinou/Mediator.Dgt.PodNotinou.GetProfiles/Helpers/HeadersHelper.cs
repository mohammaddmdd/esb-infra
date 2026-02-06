using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Helpers
{
    internal class HeadersHelper
    {
        private static void AddOrUpdate(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (headerValue is null)
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                    dispatcherMessage.RequestHeaders.Remove(headerKey);
            }
            else
            {
                if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                    dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
                else
                    dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
            }
        }

        public static void AddOrUpdateRange(Dictionary<string, string> keyValues, DispatcherMessage dispatcherMessage)
        {
            foreach (var obj in keyValues)
                AddOrUpdate(dispatcherMessage, obj.Key, obj.Value);
        }
    }
}