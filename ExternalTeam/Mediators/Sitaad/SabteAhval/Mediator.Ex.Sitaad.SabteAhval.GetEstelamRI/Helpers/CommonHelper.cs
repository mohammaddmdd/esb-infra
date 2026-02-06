using System;
using System.Text;
using Microsoft.Extensions.Logging;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Helpers
{
    public static class CommonHelper
    {        
        public static string GetConfig(ServiceBus.ApiGateway.Core.Business.MessageQueue.DispatcherMessage dispatcherMessage, string configName)
        {
            if (string.IsNullOrWhiteSpace(configName))
                return null;

            if (dispatcherMessage.StaticValues != null && dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else 
                return dispatcherMessage.ApiOptions[configName];
        }

    }
}
