using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.MakeUnCommercialPodDeposit.Helpers
{
    internal static class HeaderHelper
    {
        private static void AddOrUpdate(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
            else
                dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
        }

        public static void AddOrUpdateRange(Dictionary<string, string> keyValues, DispatcherMessage dispatcherMessage)
        {
            foreach (var obj in keyValues)
                AddOrUpdate(dispatcherMessage, obj.Key, obj.Value);
        }
    }
}
