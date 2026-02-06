using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Post.GetToken.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;

            return dispatcherMessage.ApiOptions[configName];

        }
    }
}
