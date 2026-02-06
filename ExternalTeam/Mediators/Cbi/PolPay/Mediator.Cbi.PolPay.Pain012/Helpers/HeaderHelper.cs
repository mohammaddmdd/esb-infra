using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Cbi.PolPay.Pain012.Helpers
{
    public class HeaderHelper
    {
        public static void AddRequestHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            foreach (var item in headersDictionary)
                AddHeader(dispatcherMessage, item.Key, item.Value);
        }
        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.Any(x => x.Key.Equals(headerKey, StringComparison.OrdinalIgnoreCase)))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
