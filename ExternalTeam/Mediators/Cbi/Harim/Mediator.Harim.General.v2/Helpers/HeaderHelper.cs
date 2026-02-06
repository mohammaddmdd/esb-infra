using System;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using Mediator.Harim.General.v2.Shares;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Harim.General.v2.Helpers
{
    public static class HeaderHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headers)
        {
            foreach (var header in headers)
            {
                AddHeader(dispatcherMessage, header.Key, header.Value);
            }
        }
        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
        }

        public static string GetBasicAuth(string sharedSecret, string userName)
        {
            var unixTimestamp = ((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString(CultureInfo.InvariantCulture);
            var password = "v1," + unixTimestamp + "," + unixTimestamp.ToHMAC_SHA256(sharedSecret);
            var authorization = $"{GenerateOtpConst.Basic} {Convert.ToBase64String((userName + ":" + password).ConvertToBytes())}";
            return authorization;
        }
    }
}
