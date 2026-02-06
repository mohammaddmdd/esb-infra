using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(this DispatcherMessage dispatcherMessage, string key)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(key, out var val) || string.IsNullOrWhiteSpace(val))
                return dispatcherMessage.ApiOptions[key];

            return val;
        }
    }
}
