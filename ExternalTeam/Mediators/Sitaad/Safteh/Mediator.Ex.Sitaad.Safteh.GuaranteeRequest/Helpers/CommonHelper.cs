using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;

namespace Mediator.Ex.Sitaad.Safteh.GuaranteeRequest.Helpers
{
    public static class CommonHelper
    {
        /// <summary>
        /// Retrieves a configuration value from DispatcherMessage's StaticValues or ApiOptions.
        /// </summary>
        /// <param name="dispatcherMessage">The dispatcher message containing configuration.</param>
        /// <param name="configName">The configuration key to retrieve.</param>
        /// <returns>The configuration value if found; otherwise, null.</returns>
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage == null || string.IsNullOrWhiteSpace(configName))
                return null;
            if (dispatcherMessage.StaticValues != null && dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            if (dispatcherMessage.ApiOptions != null && dispatcherMessage.ApiOptions.TryGetValue(configName, out var apiValue))
                return apiValue;
            return null;
        }
    }
}