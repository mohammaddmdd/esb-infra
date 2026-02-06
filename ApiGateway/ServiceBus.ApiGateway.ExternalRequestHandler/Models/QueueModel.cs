using Newtonsoft.Json;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Models
{
    public class QueueModel
    {
        [JsonProperty("request")]
        public Request Request { get; set; }

        [JsonProperty("value")]
        public List<Value> Value { get; set; }

        [JsonProperty("timestamp")]
        public long Timestamp { get; set; }

        [JsonProperty("status")]
        public long Status { get; set; }
    }

    public class Request
    {
        [JsonProperty("mbean")]
        public string Mbean { get; set; }

        [JsonProperty("attribute")]
        public string Attribute { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }

    public class Value
    {
        [JsonProperty("objectName")]
        public string ObjectName { get; set; }
    }
}
