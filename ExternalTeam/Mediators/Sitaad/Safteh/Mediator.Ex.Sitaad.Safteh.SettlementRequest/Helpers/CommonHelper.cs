using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;

namespace Mediator.Ex.Sitaad.Safteh.SettlementRequest.Helpers
{
    public static class CommonHelper
    {
        // Retrieves configuration value from DispatcherMessage.StaticValues or falls back to ApiOptions
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage == null || string.IsNullOrWhiteSpace(configName)) return null;
            if (dispatcherMessage.StaticValues != null && dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            if (dispatcherMessage.ApiOptions != null && dispatcherMessage.ApiOptions.TryGetValue(configName, out var optionValue) && !string.IsNullOrWhiteSpace(optionValue))
                return optionValue;
            return null;
        }

        // Maps error codes to messages using a provided error map, with fallback
        public static string MapErrorCode(string code, System.Collections.Generic.Dictionary<string, string> errorMap, string fallbackMessage = null)
        {
            if (errorMap != null && errorMap.TryGetValue(code, out var message) && !string.IsNullOrWhiteSpace(message))
                return message;
            return fallbackMessage ?? "Unknown error occurred.";
        }
    }
}