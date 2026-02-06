using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Models;
using System;
using System.Collections.Generic;

namespace ServiceBus.QueueProvider.Zipkin
{
    public static class Helpers
    {
        public static ZipkinSpan CreateSpan(long duration, EventBusOptions eventBusOptions, string remoteEndpoint,
             string topicName, string clientId,string eventUid , string producerCode, string traceId = null, bool isProducer = true, string parentId = null)
        {
            if (string.IsNullOrEmpty(traceId))
            {
                traceId = Guid.NewGuid().ToString("N");
            }
            var timestamp = ((DateTimeOffset)DateTime.Now).ToUnixTimeSeconds();


            var kind = isProducer ? "PRODUCER" : "CONSUMER";
            return new ZipkinSpan
            {
                TraceId = traceId,
                ParentId = parentId,
                Id = Guid.NewGuid().ToString("N"),
                Kind = kind,
                Name = $"ESB-{kind}",
                Timestamp = timestamp,
                Duration = duration,
                LocalEndpoint = new LocalEndpoint
                {
                    ServiceName = eventBusOptions.ServiceName,
                    Ipv4 = eventBusOptions.ServerIpPort
                },
                RemoteEndpoint = new RemoteEndpoint
                {
                    ServiceName = remoteEndpoint
                },
                Tags = new Dictionary<string, string> {
                    { "corridor.client.id", clientId },
                    { "corridor.event.uid", eventUid},
                    { "corridor.producer.code", producerCode},
                    { "corridor.topic", topicName}
                }
            };
        }




        public static string CreateHeader(long duration, EventBusOptions eventBusOptions, string topicName,string clientId, string eventUid, string producerCode)
        {
            var span = CreateSpan(duration, eventBusOptions, "", topicName,clientId,eventUid,producerCode);
            var jsonString = JsonConvert.SerializeObject(new List<ZipkinSpan> { span });
            return jsonString;
        }


    }
}
