using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Nix.SabteAsnad.GetLatestInfoV2.Helpers
{
    public static class CommonHelper
    {
        public static string GetValStaticOrApiOption(this DispatcherMessage dispatcherMessage, string configName)
        {

            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }
    }
}
