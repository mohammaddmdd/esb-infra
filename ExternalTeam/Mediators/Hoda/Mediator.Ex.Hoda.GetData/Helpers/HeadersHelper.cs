using System;
using Mediator.Ex.Hoda.GetData.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Hoda.GetData.Helpers
{
    public static class HeaderHelper
    {
        public static void AddAuthHeader(DispatcherMessage dispatcherMessage, string authHeader)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(HodaGetDataConst.Authorization))
                dispatcherMessage.RequestHeaders.Add(
                    HodaGetDataConst.Authorization
                    , new[] { $"Basic {Convert.ToBase64String(authHeader.ConvertToBytes())}" }
                    );
            else
                dispatcherMessage.RequestHeaders[HodaGetDataConst.Authorization]
                    = new[] { $"Basic {Convert.ToBase64String(authHeader.ConvertToBytes())}" };
        }
    }
}
