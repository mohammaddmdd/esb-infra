using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Barat.DraftSettlementRequest.Helpers
{
    public static class CommonHelper
    {
        /// <summary>
        /// Retrieves a configuration value from the DispatcherMessage, first checking StaticValues, then ApiOptions.
        /// </summary>
        /// <param name="dispatcherMessage">The dispatcher message containing configuration sources.</param>
        /// <param name="configName">The configuration key to retrieve.</param>
        /// <returns>The configuration value if found; otherwise, null.</returns>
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
