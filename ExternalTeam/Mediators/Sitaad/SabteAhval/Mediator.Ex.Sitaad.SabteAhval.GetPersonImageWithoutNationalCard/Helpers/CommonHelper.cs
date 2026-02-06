using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            var isExist = dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue);

            if (isExist && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }
    }
}
