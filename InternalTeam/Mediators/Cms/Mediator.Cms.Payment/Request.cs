using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.Payment
{
    public class Request
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CardPAN { get; set; }
        //[JsonProperty(Required = Required.Always)]
        public double Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        public string DepositNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string RefNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string EffectiveDate { get; set; }
    }

}
