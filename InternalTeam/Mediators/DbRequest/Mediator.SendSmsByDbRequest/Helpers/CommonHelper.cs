using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.SendSmsByDbRequest.Helpers
{
    public static class CommonHelper
    {
        public static string GetStaticValueOrApiOption(DispatcherMessage dispatcherMessage, string configName, string defaultValue = null)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out var configApiValue) && !string.IsNullOrWhiteSpace(configApiValue))
                return configApiValue;
            else
                return defaultValue;
        }
    }
}