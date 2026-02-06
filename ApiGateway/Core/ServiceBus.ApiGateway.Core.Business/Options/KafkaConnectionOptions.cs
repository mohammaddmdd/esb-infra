using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class KafkaConnectionOptions
    {
        public string MessageHeader { get; set; }
        public string MessageValue { get; set; }
        public string TopicName { get; set; }
        public string ServerAddress { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
