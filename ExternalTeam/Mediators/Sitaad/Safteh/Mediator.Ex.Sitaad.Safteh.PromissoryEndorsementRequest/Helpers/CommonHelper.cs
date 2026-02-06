using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryEndorsementRequest.Helpers
{
    /// <summary>
    /// Handles configuration parsing and value extraction for the mediator workflow.
    /// </summary>
    public static class CommonHelper
    {
        /// <summary>
        /// Retrieves a configuration value from DispatcherMessage, checking StaticValues first, then ApiOptions.
        /// </summary>
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }
    }
}
