using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.Pod.GetBranchDebit.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage,ILogger logger , string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
            {
                logger.LogInformation($"Read {configName} From StaticValues");
                return configValue;
            }
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out var optionValue) && !string.IsNullOrWhiteSpace(optionValue))
            {
                logger.LogInformation($"Read {configName} From ApiOptions");
                return optionValue;
            }
            else
                return string.Empty;
           
        }
    }
}
