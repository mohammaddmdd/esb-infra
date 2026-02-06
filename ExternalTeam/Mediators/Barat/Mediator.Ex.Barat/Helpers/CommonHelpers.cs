using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Barat.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName, string defaultValue = null)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else 
                return defaultValue;
        }
    }
}
