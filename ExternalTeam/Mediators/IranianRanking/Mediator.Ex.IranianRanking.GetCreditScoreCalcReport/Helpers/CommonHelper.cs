using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.IranianRanking.GetCreditScoreCalcReport.Helpers
{
    public static class CommonHelper
    {
        public static string GetStaticOrApiOption(this DispatcherMessage dispatcherMessage, string key)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(key, out var val) || string.IsNullOrWhiteSpace(val))
                val = dispatcherMessage.ApiOptions[key];

            return val;
        }
    }
}
