using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;

namespace MediatorTests.Public.Pol.DotinPol.SemanticError.Helpers
{
    internal  class PrereqiuisitProvider
    {
        public static void Set(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            var random = new Random();
            dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            dispatcherMessage.RequestHeaders.Add("x-tx-id", new string[] { random.Next().ToString() });
            dispatcherMessage.RequestHeaders.Add("x-message-type", new string[] { random.Next().ToString() });
            dispatcherMessage.RequestHeaders.Add("x-creditor-bic", new string[] { random.Next().ToString() });
            dispatcherMessage.RequestHeaders.Add("x-debtor-bic", new string[] { random.Next().ToString() });
            dispatcherMessage.RequestHeaders.Add("x-ip-date-time-gregorian", new string[] { "2021-04-14T13:56:30" });
            dispatcherMessage.RequestHeaders.Add("x-ip-date-time-solar", new string[] { "1400-01-25T13:56:30" });
        }
    }
}
