using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.SendSms.SmsPattern.Helpers
{
    public static class CommonHelper
    {
        public static string GetConfig(this DispatcherMessage dispatcherMessage, string key, string defValue = "")
        {
            if (dispatcherMessage.StaticValues.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val))
                return val;
            else if (dispatcherMessage.ApiOptions.TryGetValue(key, out var opt) && !string.IsNullOrWhiteSpace(opt))
                return opt;
            else
                return defValue;
        }
    }
}
