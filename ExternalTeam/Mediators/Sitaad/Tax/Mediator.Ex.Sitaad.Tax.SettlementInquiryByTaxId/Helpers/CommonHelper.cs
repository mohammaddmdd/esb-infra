using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Helpers
{
    public static class CommonHelper
    {
        /// <summary>
        /// Retrieves a configuration value from DispatcherMessage, checking StaticValues first, then ApiOptions.
        /// </summary>
        /// <param name="dispatcherMessage">The DispatcherMessage containing configuration sources.</param>
        /// <param name="configName">The name of the configuration value to retrieve.</param>
        /// <returns>The configuration value if found; otherwise, null.</returns>
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {

            if (dispatcherMessage.StaticValues != null && dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
           
        }
    }
}
