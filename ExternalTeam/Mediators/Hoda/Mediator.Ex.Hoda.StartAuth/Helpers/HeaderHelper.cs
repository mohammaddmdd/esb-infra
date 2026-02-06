using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;

namespace Mediator.Ex.Hoda.StartAuth.Helpers
{
    public static class HeaderHelper
    {
        public static void AddAuthHeader(DispatcherMessage dispatcherMessage, string authHeader)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String(authHeader.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { $"Basic {Convert.ToBase64String(authHeader.ConvertToBytes())}" };
        }
    }
}
