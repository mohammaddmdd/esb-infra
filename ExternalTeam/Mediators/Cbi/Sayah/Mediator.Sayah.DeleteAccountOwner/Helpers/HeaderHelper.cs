using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Sayah.DeleteAccountOwner.Helpers
{
    public static class HeaderHelper
    {
        public static void AddSoapHeader(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"))
                dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { $"http://tempuri.org/ISayahService/DeleteAccountOwner" });
            else
                dispatcherMessage.RequestHeaders["SOAPAction"] = new[] { $"http://tempuri.org/ISayahService/DeleteAccountOwner" };
        }

        public static void AddAuthHeader(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions["SayahUsername"]}:{dispatcherMessage.ApiOptions["SayahPassword"]}";

            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" };
        }
    }
}


