using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetPersonFinancialPenaltiesData.Helpers
{
    public static class HeaderHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var keyValue in keyValues)
                AddHeader(dispatcherMessage, keyValue.Key, keyValue.Value);
        }

        public static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, [headerValue]);
            else
                dispatcherMessage.RequestHeaders[headerKey] = [headerValue];
        }
    }
}
