using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Dgt.Pod.Podium.GetLastConscriptStatus.Start.Helpers
{
    public class CommonHelper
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
