using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Sayah.TransferAccountOwner.Builders.HeaderBuilder
{
    public class HeaderBuilder
    {
        public static Dictionary<string, string> CalculateHeaders(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions["SayahUsername"]}:{dispatcherMessage.ApiOptions["SayahPassword"]}";

            return new Dictionary<string, string>
            {
                { "SOAPAction", "http://tempuri.org/ISayahService/TransferAccountOwner" },
                { "Authorization", $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}"}
            };
        }
    }
}
