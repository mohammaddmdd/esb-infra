using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers
{
    public static class HeaderHelper
    {
        private static void AddOrUpdate(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
        }

        public static void AddOrUpdateRange(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var obj in keyValues)
                AddOrUpdate(dispatcherMessage, obj.Key, obj.Value);
        }
    }
}
