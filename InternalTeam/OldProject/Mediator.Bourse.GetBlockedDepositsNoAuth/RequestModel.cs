using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Bourse.GetBlockedDepositsNoAuth
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always, PropertyName = "clientAddress")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ClientAddress { get; set; }

        [Description("شناسه کارگزاری بورس")]
        [JsonProperty(Required = Required.Always, PropertyName = "brokerId")]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BrokerId { get; set; }

        [JsonProperty(PropertyName = "timestamp")]
        [Description("yyyy/MM/dd HH:mm:ss:fff")]
        public string Timestamp { get; set; }
    }
}
