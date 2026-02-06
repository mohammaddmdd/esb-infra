using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator.Helpers
{
    public class CommonHelper
    {
        public static bool IsPodIban(DispatcherMessage dispatcherMessage, string iban)
        {
            if ((iban.ToUpper().StartsWith("IR") && iban.Substring(4, 8) == GetConfig(dispatcherMessage, "PodIbanPattern", "05700777")) ||
                 (iban.Contains(".") && iban.SplitString(".")[0] == "777")
               )
                return true;
            else
                return false;
        }

        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName, string defaultStr = null)
        {
            var isExist = dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue);

            if (isExist && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out var opt) && !string.IsNullOrWhiteSpace(opt))
                return opt;
            else
                return defaultStr;
        }
    }
}
