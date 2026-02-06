using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Fida.GetToken.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            var isExist = dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue);

            if (isExist && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out var apiOpt) && !string.IsNullOrWhiteSpace(apiOpt))
                return apiOpt;
            else
                return string.Empty;
        }
    }
}
