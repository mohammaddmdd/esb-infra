using System;
using System.Globalization;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sahand.RequestActivationCode.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            foreach (var item in headersDictionary)
            {
                AddHeader(dispatcherMessage, item.Key, item.Value);
            }
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.Any(x => x.Key.Equals(headerKey, StringComparison.OrdinalIgnoreCase)))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
        }

        public static string GenerateBasicAuth(string sharedSecret, string sahandUserName)
        {
            var unixTimestamp = ((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString(CultureInfo.InvariantCulture);
            var password = "v1," + unixTimestamp + "," + unixTimestamp.ToHMAC_SHA256(sharedSecret);
            var authorization = $"Basic {Convert.ToBase64String((sahandUserName + ":" + password).ConvertToBytes())}";
            return authorization;
        }
    }
}
