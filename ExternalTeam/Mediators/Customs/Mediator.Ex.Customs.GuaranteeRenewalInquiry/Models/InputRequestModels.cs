using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Customs.GuaranteeRenewalInquiry.Models
{
    public class InputRequest
    {
        [Description("شماره ضمانتنامه گمرک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomsGuaranteeNumber { get; set; }

        [Description("تاریخ سررسید جدید")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1207")]
        public string GuaranteeExpirationDate { get; set; }
    }
}
