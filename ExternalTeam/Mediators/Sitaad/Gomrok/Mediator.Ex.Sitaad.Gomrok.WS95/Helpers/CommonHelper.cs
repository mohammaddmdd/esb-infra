// CommonHelper.cs
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Gomrok.WS95.Helpers
{
    public static class CommonHelper
    {
        /// <summary>
        /// Retrieves a configuration value from DispatcherMessage, first checking StaticValues, then ApiOptions.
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
