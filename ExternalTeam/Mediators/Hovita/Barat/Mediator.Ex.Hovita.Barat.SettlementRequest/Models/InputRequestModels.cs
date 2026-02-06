using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.SettlementRequest.Models
{
    public interface IRequestBody { }
    public class InputRequest : IRequestBody
    {
        [Description("مبلغ تسويه")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string SettlementAmount { get; set; }

        [Description("شماره شناسه ملي دارنده برات ")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:11)=>1114;")]
        public string OwnerNationalNumber { get; set; }

        [Description("شناسه يكتاي ۱6 رقمي برات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(16:16)=>1114;")]
        public string DraftId { get; set; }
        
        [Description("رشته ی شامل اطلاعات کارگزار")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }        
    }
}
