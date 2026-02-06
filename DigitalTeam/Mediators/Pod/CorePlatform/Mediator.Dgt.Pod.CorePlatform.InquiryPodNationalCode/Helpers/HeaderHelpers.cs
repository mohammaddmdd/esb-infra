using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Helpers
{
    public static class HeaderHelpers
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> headersDictionary)
        {
            foreach (var item in headersDictionary)
                AddHeader(dispatcherMessage, item.Key, item.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string headerKey, string headerValue)
        {
            if (!string.IsNullOrEmpty(headerValue))
            {
                if (!dispatcherMessage.RequestHeaders.ContainsKey(headerKey))
                    dispatcherMessage.RequestHeaders.Add(headerKey, new[] { headerValue });
                else
                    dispatcherMessage.RequestHeaders[headerKey] = new[] { headerValue };
            }
        }
    }
}
