using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Proxy.Military.Dispatch.Helpers
{
    public class CommonHelpers
    {
        public static string GetStaticOrApiOption(DispatcherMessage dispatcherMessage, string configName)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) || string.IsNullOrWhiteSpace(configValue))
                configValue = dispatcherMessage.ApiOptions[configName];

            return configValue;
        }
    }
}
