using System.Collections.Generic;
using System.Linq;
using Mediator.Proxy.Kafka.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Proxy.Kafka.Helpers
{
    public static class HeadersHelper
    {
        public static void AddHeader(Dictionary<string, string> kafkaHeaders, string headerKey, string headerValue)
        {
            if (!kafkaHeaders.ContainsKey(headerKey))
                kafkaHeaders.Add(headerKey, headerValue);
            else
                kafkaHeaders[headerKey] = headerValue;
        }

        public static void AddHeaders(DispatcherMessage dispatcherMessage, Dictionary<string, string> kafkaHeaders, string[] requiredApiKeys)
        {
            AddHeaders(dispatcherMessage.RequestHeaders, kafkaHeaders, requiredApiKeys);
        }

        public static void AddHeaders(Dictionary<string, string[]> fromDictionary, Dictionary<string, string> toDictionary, string[] requiredApiKeys)
        {
            foreach (var header in fromDictionary)
                if (requiredApiKeys.Contains(header.Key, new HeaderKeyComparer()))
                    if (!toDictionary.ContainsKey(header.Key))
                        toDictionary.Add(header.Key, header.Value.FirstOrDefault());
                    else
                        toDictionary[header.Key] = header.Value.FirstOrDefault();
        }
    }
}
