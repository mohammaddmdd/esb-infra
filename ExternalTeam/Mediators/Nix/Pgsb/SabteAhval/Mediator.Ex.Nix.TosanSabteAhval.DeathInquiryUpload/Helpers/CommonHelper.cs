using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Nix.TosanSabteAhval.DeathInquiryUpload.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) || string.IsNullOrWhiteSpace(configValue))
                configValue = dispatcherMessage.ApiOptions[configName];

            return configValue;
        }
    }
}
