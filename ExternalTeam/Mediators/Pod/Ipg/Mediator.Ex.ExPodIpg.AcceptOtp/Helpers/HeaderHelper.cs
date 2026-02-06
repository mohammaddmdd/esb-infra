using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.PodIpg.AcceptOtp.Models;

namespace Mediator.Ex.PodIpg.AcceptOtp.Helpers
{
    public static class HeaderHelper
    {
        public static void AddOrUpdateRange(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var obj in keyValues)
                AddOrUpdate(dispatcherMessage, obj.Key, obj.Value);
        }
        private static void AddOrUpdate(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
        }


        
    }
}
