using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sayah.CustomerHasCommonShebaId.Helpers
{
    public class CommonHelper
    {
        public static string GetApiOptionOrSataticValue(DispatcherMessage dispatcherMessage, string configName)
        {
            var isExist = dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue);

            if (isExist && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }
    }
}
