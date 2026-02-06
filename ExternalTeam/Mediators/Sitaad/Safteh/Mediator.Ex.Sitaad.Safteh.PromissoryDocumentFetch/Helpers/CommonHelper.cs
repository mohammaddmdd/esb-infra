using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryDocumentFetch.Helpers
{
    public static class CommonHelper
    {
        /// <summary>
        /// Retrieves configuration value from DispatcherMessage's StaticValues or ApiOptions.
        /// </summary>
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage == null || string.IsNullOrWhiteSpace(configName))
                return null;
            if (dispatcherMessage.StaticValues != null && dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (dispatcherMessage.ApiOptions != null && dispatcherMessage.ApiOptions.TryGetValue(configName, out var apiOptionValue) && !string.IsNullOrWhiteSpace(apiOptionValue))
                return apiOptionValue;
            else
                return null;
        }

        /// <summary>
        /// Safely extracts a value from a dictionary.
        /// </summary>
        public static string GetValue(System.Collections.Generic.IDictionary<string, string> dict, string key)
        {
            if (dict != null && dict.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
                return value;
            return null;
        }

        /// <summary>
        /// Returns a safe error message from an exception.
        /// </summary>
        public static string GetErrorMessage(Exception ex)
        {
            return ex?.Message ?? "Unknown error occurred.";
        }
    }
}
