using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Nix.Transport.LicenceInquiry.Helpers
{
    public class HeadersHelper
    {
        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> keyValues)
        {
            foreach (var item in keyValues)
                AddHeader(dispatcherMessage, item.Key, item.Value);
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, string key, string value)
        {
            var header = dispatcherMessage.RequestHeaders.Keys.FirstOrDefault(x => x.Equals(key, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(header))
                dispatcherMessage.RequestHeaders.Add(key, new string[] { value });
            else
                dispatcherMessage.RequestHeaders[header] = new string[] { value };
        }
    }
}
