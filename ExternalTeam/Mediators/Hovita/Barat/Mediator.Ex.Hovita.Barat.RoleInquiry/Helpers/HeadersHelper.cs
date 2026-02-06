using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Hovita.Barat.RoleInquiry.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            var existHeader = dispatcherMessage.RequestHeaders.Keys.Any(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));

            if (existHeader)
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
            else
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
        }
    }
}
