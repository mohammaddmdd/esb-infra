using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Topup.Ebtekar.InternetPackReserve.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PhoneNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        public string ExtSaleID { get; set; }

        public string SaleDescription { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Operator { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PackType { get; set; }

        public string CardNo { get; set; }

        public string CardType { get; set; }

        public string ChannelID { get; set; }
    }
}
