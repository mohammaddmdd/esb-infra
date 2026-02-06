using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Helpers
{
    public class HeaderHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string[]> headersDictionary)
        {
            foreach (var item in headersDictionary)            
                AddHeader(dispatcherMessage, item.Key, item.Value.First());            
        }
        public static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
