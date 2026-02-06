

using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Barat.DraftSettlementFinalize.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage == null || string.IsNullOrWhiteSpace(configName))
                return null;

            if (dispatcherMessage.StaticValues != null && dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }
    }
}
