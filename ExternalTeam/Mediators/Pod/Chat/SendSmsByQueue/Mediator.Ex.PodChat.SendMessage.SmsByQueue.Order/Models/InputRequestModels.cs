using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Ex.PodChat.SendMessage.SmsByQueue.Order
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string MessageBody { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> MobileNumbers { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string SmsType { get; set; }
    }
}
