using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseAutoDebitPaymentProfile
    {
        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("retryEnabled")]
        public bool? RetryEnabled { get; set; }

        [JsonProperty("autoDebitMaxAmount")]
        public decimal? AutoDebitMaxAmount { get; set; }

        [JsonProperty("autoDebitPaymentOrder")]
        public string AutoDebitPaymentOrder { get; set; }

        [JsonProperty("automaticDelayType")]
        public long? AutomaticDelayType { get; set; }

        [JsonProperty("isActive")]
        public bool? IsActive { get; set; }

        [JsonProperty("enableDisableAutoDebitMaxAmount")]
        public long? EnableDisableAutoDebitMaxAmount { get; set; }

        [JsonProperty("automaticDelayDays")]
        public long? AutomaticDelayDays { get; set; }

        [JsonProperty("desc")]
        public string Desc { get; set; }

        [JsonProperty("automaticAdjust")]
        public bool? AutomaticAdjust { get; set; }
    }
}
