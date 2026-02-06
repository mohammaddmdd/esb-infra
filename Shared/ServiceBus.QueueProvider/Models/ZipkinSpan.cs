using Newtonsoft.Json;
using System.Collections.Generic;

namespace ServiceBus.QueueProvider.Models
{
    public class ZipkinSpan
    {
        [JsonProperty("traceId")]
        public string TraceId { get; set; }

        [JsonProperty("parentId", NullValueHandling = NullValueHandling.Ignore)]
        public string ParentId { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("kind")]
        public string Kind { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("timestamp")]
        public long Timestamp { get; set; }

        [JsonProperty("duration")]
        public long Duration { get; set; }

        [JsonProperty("localEndpoint")]
        public LocalEndpoint LocalEndpoint { get; set; }

        [JsonProperty("remoteEndpoint")]
        public RemoteEndpoint RemoteEndpoint { get; set; }

        [JsonProperty("tags")]
        public Dictionary<string, string> Tags { get; set; }
    }

    public class LocalEndpoint
    {
        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }

        [JsonProperty("ipv4")]
        public string Ipv4 { get; set; }
    }

    public class RemoteEndpoint
    {
        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }
    }
}
