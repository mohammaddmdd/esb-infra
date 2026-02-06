using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Order.Helpers
{
    public static class CommonHelper
    {
        public static string GetValStaticOrApiOption(this DispatcherMessage dispatcherMessage, string key, string defaultValue = null)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(key, out var val))
                if (!dispatcherMessage.ApiOptions.TryGetValue(key, out val))
                    val = defaultValue;

            return val;
        }
    }
}
