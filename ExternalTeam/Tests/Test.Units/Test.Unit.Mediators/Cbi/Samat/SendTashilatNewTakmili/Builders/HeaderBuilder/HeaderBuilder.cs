using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Builders.HeaderBuilder
{
    public class HeaderBuilder
    {
        public static Dictionary<string, string> Create(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{dispatcherMessage.ApiOptions["SamatUsername"]}:{dispatcherMessage.ApiOptions["SamatPassword"]}";

            Dictionary<string, string> result = new Dictionary<string, string>
            {
                {"SOAPAction", "http://tempuri.org/ISamatService/SendTashilatNewTakmili"},
                { "Authorization", $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}" }
            };

            return result;
        }
    }
}
