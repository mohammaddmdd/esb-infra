using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Helpers
{
    public class CommonHelper
    {
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configName];
        }
        public static void AddResponseHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            foreach (var item in headersDictionary)
                AddResponseHeader(dispatcherMessage, item.Key, item.Value);
        }

        private static void AddResponseHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            dispatcherMessage.ResponseHeaders = dispatcherMessage.ResponseHeaders is null ? new Dictionary<string, string[]>() : dispatcherMessage.ResponseHeaders;

            if (!dispatcherMessage.ResponseHeaders.Any(x => x.Key.Equals(headerKey, StringComparison.OrdinalIgnoreCase)))
                dispatcherMessage.ResponseHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.ResponseHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
