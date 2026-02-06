using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Calculator.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName, string defValue = null)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out var configApiValue) && !string.IsNullOrWhiteSpace(configApiValue))
                return configApiValue;
            else
                return defValue;
        }
    }
}
