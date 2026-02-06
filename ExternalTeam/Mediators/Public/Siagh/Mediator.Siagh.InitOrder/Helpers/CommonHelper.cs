using Mediator.Siagh.InitOrder.Enums;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;

namespace Mediator.Siagh.InitOrder.Helpers
{
    public class CommonHelper
    {
        public static void RemoveHeader(DispatcherMessage dispatcherMessage, string headerName)
        {
            if (dispatcherMessage.RequestHeaders.ContainsKey(headerName))
                dispatcherMessage.RequestHeaders.Remove(headerName);
        }

        public static ApiName ExtractApiName(string apiName)
        {
            if (apiName.Contains("inquiry", StringComparison.OrdinalIgnoreCase))
            {
                return ApiName.Inquiry;
            }
            else if (apiName.Contains("unblock", StringComparison.OrdinalIgnoreCase))
            {
                return ApiName.UnBlock;
            }
            else if (apiName.Contains("block", StringComparison.OrdinalIgnoreCase))
            {
                return ApiName.Block;
            }
            else
                return ApiName.Unknown;
        }

        public static string ExtractData(JObject input, string propName)
        {
            input.TryGetValue(propName, StringComparison.OrdinalIgnoreCase, out var jToken);
            var prop = jToken?.Value<string>();
            return prop;
        }
    }   
}
