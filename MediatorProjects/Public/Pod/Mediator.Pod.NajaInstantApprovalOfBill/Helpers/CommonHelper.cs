using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Pod.NajaInstantApprovalOfBill.Helpers
{
    public static class CommonHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var obj in keyValues)
                AddHeader(dispatcherMessage, obj.Key, obj.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (dispatcherMessage.RequestHeaders.Keys.Any(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase)))
                dispatcherMessage.RequestHeaders.Add(headerKey, new string[] { headerValue });
            else
                dispatcherMessage.RequestHeaders[headerKey] = new string[] { headerValue };
        }
    }
}
