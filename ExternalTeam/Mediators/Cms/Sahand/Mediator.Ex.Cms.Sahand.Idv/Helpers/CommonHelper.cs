using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Cms.Sahand.Idv.Helpers;
public static class CommonHelper
{
    public static string GetConfig(this DispatcherMessage dispatcherMessage, string key, string defaultVal = "")
    {
        if (dispatcherMessage.StaticValues.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val))
            return val;
        if (dispatcherMessage.ApiOptions.TryGetValue(key, out var apiOpt) && !string.IsNullOrWhiteSpace(apiOpt))
            return apiOpt;
        else
            return defaultVal;
    }
}
