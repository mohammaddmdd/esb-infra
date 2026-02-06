using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SaftehV3Hovita.SettlementRequest.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره/ شناسه ملي دارنده سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string OwnerNN { get; set; }

        /// <summary>
        /// مبلغ تسويه
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::)=>1194;")]
        public long? SettlementAmount { get; set; }

        /// <summary>
        /// شناسه يكتاي سفته
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PromissoryId { get; set; }

        /// <summary>
        /// اطلاعات كارگزار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string ClientInfo { get; set; }
    }
}
