
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Shaparak.StatementInquiry.GetAccountInfoLight.Helpers
{
    public static class CommonHelpers
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
            {
                dispatcherMessage.ApiOptions.TryGetValue(configName, out configValue);
                return configValue;
            }
        }
    }
}
