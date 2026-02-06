using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Pol.PolCallback.Helpers
{
    public static class CommonHelper
    {
        public static string GetStaticValueOrApiOption(DispatcherMessage dispatcherMessage, string configName)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) || string.IsNullOrWhiteSpace(configValue))
                configValue = dispatcherMessage.ApiOptions[configName];

            return configValue;
        }
    }
}
