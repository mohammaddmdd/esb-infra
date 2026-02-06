using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mediator.Ex.Urlencoded.Order.Helpers
{
    public static class CommonHelper
    {
        public static List<KeyValuePair<string, string>> ExtractKeyValuePair(string input)
        {
            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            var keyValue = input.SplitString("?").LastOrDefault()?.SplitString("&")?.ToList();

            keyValue.ForEach(kv =>
            {
                var pair = kv.SplitString("=");
                urlEncodedParams.Add(new KeyValuePair<string, string>(HttpUtility.UrlDecode(pair.FirstOrDefault()), HttpUtility.UrlDecode(pair.LastOrDefault())));
            });

            return urlEncodedParams;
        }

        public static void RemoveHeaders(DispatcherMessage dispatcherMessage)
        {
            var headers = SystemSettings.RequestManagerOptions.StaticTransformInputHeaders?.SplitString(",").ToList();
            headers.Add("ClientIP");

            headers.ForEach(header =>
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey(header))
                    dispatcherMessage.RequestHeaders.Remove(header);
            });
        }
    }
}

