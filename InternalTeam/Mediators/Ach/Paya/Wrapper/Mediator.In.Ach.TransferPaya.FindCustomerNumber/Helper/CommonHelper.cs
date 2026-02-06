using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Ach.TransferPaya.FindCustomerNumber.Helper
{
    public static class CommonHelper
    {
        public static string GetConfig(this DispatcherMessage dispatcherMessage, string configKey)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configKey, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
            {
                dispatcherMessage.ApiOptions.TryGetValue(configKey, out var enableSamsonite);
                return enableSamsonite;
            }

        }

    }
}
