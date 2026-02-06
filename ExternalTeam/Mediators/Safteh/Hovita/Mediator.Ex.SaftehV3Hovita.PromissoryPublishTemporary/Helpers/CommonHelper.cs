using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishTemporary.Helpers
{
    public static class CommonHelper
    {
        public static string GetApiOptionOrStaticVal(DispatcherMessage dispatcherMessage, string configName, string defaultValue = null)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var staticValue) && !string.IsNullOrWhiteSpace(staticValue))
                return staticValue;
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return defaultValue;
        }
    }
}
