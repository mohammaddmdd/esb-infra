using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Shaparak.CardHolderNumberVerification.Shared;

namespace Mediator.Ex.Shaparak.CardHolderNumberVerification.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, string authHeader)
        {            
            if (!dispatcherMessage.RequestHeaders.ContainsKey(CardHolderNumberVerificationConst.Authorization))
                dispatcherMessage.RequestHeaders.Add(CardHolderNumberVerificationConst.Authorization, new[] { $"Basic {Convert.ToBase64String(authHeader.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders[CardHolderNumberVerificationConst.Authorization] = new[] { $"Basic {Convert.ToBase64String(authHeader.ConvertToBytes())}" };
        }
    }
}
