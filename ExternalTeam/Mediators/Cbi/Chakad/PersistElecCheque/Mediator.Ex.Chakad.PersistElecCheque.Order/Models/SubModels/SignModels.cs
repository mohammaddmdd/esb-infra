using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.PersistElecCheque.Order.Models.SubModels
{
    public class InputSign
    {
        [Description("بسته داده")]
        public string Cms { get; set; }
        
        [Description("وضعیت امضا")]
        [JsonProperty(Required = Required.Always)]
        public int SigningStatus { get; set; }

        [Description("کد شهاب امضا کننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string SignerShahabId { get; set; }

        [Description("نوع توکن مشتری")]
        [JsonProperty(Required = Required.Always)]       
        public int TokenType { get; set; }

        [Description("کد شهاب سازمان امضا کننده")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string SignerOrganizationShahabId { get; set; }

        [Description("مهر حقوقی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::9)=>1194")]
        public int LegalStamp { get; set; }
        
        [Description("تاریخ شمسی امضا")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(14:14)=>1114;PDateTime(yyyyMMddHHmmss)=>1207")]
        public string SignDate { get; set; }
    }
}
