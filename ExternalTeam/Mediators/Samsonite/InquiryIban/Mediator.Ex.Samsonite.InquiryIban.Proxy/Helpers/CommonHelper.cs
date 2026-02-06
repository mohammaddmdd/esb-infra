using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Samsonite.InquiryIban.Proxy.Helpers
{
    public class CommonHelper
    {
        public static string GetStaticValueOrApiOption(DispatcherMessage dispatcherMessage, string configName, string defaultValue = null)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out var apiConfigValue) && !string.IsNullOrWhiteSpace(apiConfigValue))
                return apiConfigValue;
            else
                return defaultValue;
        }
    }
}
