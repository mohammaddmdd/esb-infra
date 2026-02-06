using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Gomrok.WS97.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (string.IsNullOrWhiteSpace(configName))
                return null;

            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) &&
                !string.IsNullOrWhiteSpace(configValue))
                return configValue;

            else
                return dispatcherMessage.ApiOptions[configName];
                

        }
    }
}
