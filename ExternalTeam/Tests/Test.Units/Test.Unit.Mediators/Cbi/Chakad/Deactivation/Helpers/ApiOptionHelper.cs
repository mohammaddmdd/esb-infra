using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.Deactivation.Helpers
{
    internal class ApiOptionHelper
    {
        public static void AddOptions(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            foreach (var item in headersDictionary)
                AddOption(dispatcherMessage, item.Key, item.Value);
        }
        public static void AddOption(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!dispatcherMessage.ApiOptions.ContainsKey(headerKey))
                dispatcherMessage.ApiOptions.Add(headerKey, headerValue);
            else
                dispatcherMessage.ApiOptions[headerKey] = headerValue;
        }
    }
}
