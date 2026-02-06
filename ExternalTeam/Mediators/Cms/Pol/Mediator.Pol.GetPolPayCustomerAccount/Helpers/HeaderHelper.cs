using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Pol.GetPolPayCustomerAccount.Helpers
{
    public class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            var header = dispatcherMessage.ResponseHeaders.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(header))
                dispatcherMessage.ResponseHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.ResponseHeaders[header] = new string[] { headerValue };
        }
    }
}
