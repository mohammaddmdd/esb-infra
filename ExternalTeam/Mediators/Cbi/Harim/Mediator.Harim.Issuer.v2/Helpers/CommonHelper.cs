using Google.Protobuf.WellKnownTypes;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Harim.Issuer.v2.Helpers
{
    public static class CommonHelper
    {
        public static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }
        public static string GetConfig(DispatcherMessage dispatcherMessage, string configName)
        {
            var isExist = dispatcherMessage.StaticValues.TryGetValue(configName, out var configValue);

            if (isExist && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else if (dispatcherMessage.ApiOptions.TryGetValue(configName, out var apiOpt) && !string.IsNullOrWhiteSpace(apiOpt))

                return apiOpt;
            else 
                return string.Empty;

        }
    }
}
