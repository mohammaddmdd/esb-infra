using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.Safteh.PublishRequestInfo.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }
    }
}
