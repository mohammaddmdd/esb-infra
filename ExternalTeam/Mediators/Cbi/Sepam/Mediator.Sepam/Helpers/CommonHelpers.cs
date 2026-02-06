using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Sepam.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue);
                
            return configValue;
        }
    }
}
