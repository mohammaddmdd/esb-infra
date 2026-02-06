using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Result.Helpers
{
    public static class CommonHelper
    {
        public static string GetValStaticOrApiOption(this DispatcherMessage dispatcherMessage, string key)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(key, out var val) || string.IsNullOrWhiteSpace(val))
                val = dispatcherMessage.ApiOptions[key];

            return val;
        }
    }
}
