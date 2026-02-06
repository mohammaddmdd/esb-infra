using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }

        public static long DecimalStringToLong(this string obj, long defaultValue = 0)
        {
            if (decimal.TryParse(obj, out var decimalValue))
            {
                string decimalString = decimalValue.ToString();
                if (long.TryParse(decimalString.SplitString(".").FirstOrDefault(), out var longValue))
                    return longValue;
                else
                    return defaultValue;
            }
            else
                return defaultValue;
        }

        public static string DecimalStringToLongString(this string obj, long defaultValue = 0)
        {
            return DecimalStringToLong(obj, defaultValue).ToSafeString();
        }        
    }
}
