using System.ComponentModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.DoClear.Models
{
    public class DoClear
    {
        [Description("بانك رفع سوء كننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(10::99)=>1417")]
        public int ClearedBankCode { get; set; }

        [Description("شعبه رفع سوء كننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:5)=>1114")]
        public string ClearedBranch { get; set; }

        [Description("تاريخ رفع سوء")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1194")]
        public string ClearedDate { get; set; }

        [Description("نوع رفع سوء")]
        [JsonProperty(Required = Required.Always)]
        public int ClearedType { get; set; }

        [Description("كد رهگيري چك")]
        [JsonProperty(Required = Required.Always)]
        public long IdCheque { get; set; }
    }
}
