using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Helpers
{
    public class ApiOptionHelper
    {
        public static void AddToApiOptions(DispatcherMessage dispatcherMessage, Dictionary<string, string> options)
        {
            if (dispatcherMessage.ApiOptions == null)
                dispatcherMessage.ApiOptions = new Dictionary<string, string>();

            foreach (var option in options)
            {
                if (!dispatcherMessage.ApiOptions.ContainsKey(option.Key))
                    dispatcherMessage.ApiOptions.Add(option.Key, option.Value);
                else
                    dispatcherMessage.ApiOptions[option.Key] = option.Value;
            }
        }
    }
}
