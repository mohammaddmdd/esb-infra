using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Pol.PolPain002.Helpers
{
    public class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(configName, out string configValue) || string.IsNullOrWhiteSpace(configValue))
                 configValue = dispatcherMessage.ApiOptions[configName];

            return configValue;
        }
    }
}
