using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseFacilityInstallmentInterval
    {
        [JsonProperty("fromAmount")]
        public string FromAmount { get; set; }

        [JsonProperty("toAmount")]
        public string ToAmount { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }
}
