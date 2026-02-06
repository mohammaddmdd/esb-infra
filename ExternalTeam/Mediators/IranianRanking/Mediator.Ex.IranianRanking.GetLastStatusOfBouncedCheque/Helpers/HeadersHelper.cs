using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.IranianRanking.GetLastStatusOfBouncedCheque.Helpers
{
    public static class HeadersHelper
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
