using Newtonsoft.Json;
using System;

namespace ServiceBus.QueueProvider.Models
{
    public class IKafkaAbstractMessage
    {
        [JsonProperty("producerCode")]
        public string ProducerCode { get; set; }

        [JsonProperty("responseTopic")]
        public string ResponseTopic { get; set; }
     
        [JsonProperty("eventUid")]
        public string EventUid { get; set; }

        [JsonProperty("tags")]

        public string[] Tags { get; set; }

        [JsonProperty("dateTime")]
        public long DateTime { get; set; }
        [JsonProperty("version")]
        public int Version { get; set; }


    }

}
