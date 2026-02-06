using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Customs.PreGuaranteeIssuanceInquiry.Models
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

        [Description("شماره حساب ذینفع")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BeneficiaryAccountNumber { get; set; }

        [Description("شناسه ملی ضمانت خواه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ApplicantNationalId { get; set; }

        [Description("مبلغ ضمانت")]
        [JsonProperty(Required = Required.Always)]
        public long GuaranteeAmount { get; set; }
    }
}
