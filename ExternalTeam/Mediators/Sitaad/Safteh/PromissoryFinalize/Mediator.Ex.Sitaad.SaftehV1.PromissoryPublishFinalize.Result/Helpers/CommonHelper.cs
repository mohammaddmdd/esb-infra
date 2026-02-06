using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Result.Helpers
{
    public static class CommonHelper
    {
        public static string GetStaticValueOrApiOption(DispatcherMessage dispatcherMessage, string configName, string defaultValue)
        {

            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out var apiOption) && !string.IsNullOrWhiteSpace(apiOption))
                return apiOption;
            else
                return defaultValue;
        }
    }
}
