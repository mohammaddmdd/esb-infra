using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Barat.BankTransferCode.Helpers
{
    public class HeaderHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            foreach (var item in headersDictionary)            
                AddHeader(dispatcherMessage, item.Key, item.Value);            
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
