using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Infra.MessageQueue
{
    public class KafkaMessageModel
    {
        public Dictionary<string, string> Headers { get; set; }
        public object Content { get; set; }
        public string ProducerCode { get; set; }
        public decimal Version { get; set; }
        public string EventUid { get; set; }
        public string DateTime { get; set; }
        public string Route { get; set; }
        public string GroupId { get; set; }
        public string Response { get; set; }
    }
}
