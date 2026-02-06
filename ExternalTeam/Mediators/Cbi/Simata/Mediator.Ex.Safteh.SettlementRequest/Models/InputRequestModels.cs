using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Safteh.SettlementRequest.Models
{
    public class InputRequest
    {
        [Description("شناسه یکتای سفته")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PromissoryId { get; set; }

        [Description("شماره/شناسه ملی دارنده سفته")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string OwnerNN { get; set; }

        [Description("کد ثنای دارنده سفته")]
        public string OwnerSanaCode { get; set; }

        [Description("مبلغ تسویه")]
        public long? SettlementAmount { get; set; }

        [Description("شناسه کلاینت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }
    }
}
