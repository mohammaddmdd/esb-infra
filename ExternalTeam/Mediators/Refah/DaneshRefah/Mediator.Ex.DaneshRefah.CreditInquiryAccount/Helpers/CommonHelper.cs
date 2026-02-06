using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Globalization;
using System;

namespace Mediator.Ex.DaneshRefah.CreditInquiryAccount.Helpers
{
    public class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            var isExist = dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue);

            if (isExist && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }

        public static string GetCurrentDateTimeWithTimeZone()
        {
            DateTime now = DateTime.Now;
            string dateTimeFormat = "yyyy-MM-ddTHH:mm:ss.fffzzz";
            var date = now.ToString(dateTimeFormat, CultureInfo.InvariantCulture);
            return date;
        }
    }
}
