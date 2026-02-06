using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseFeeItem
    {
        [JsonProperty("feeItemDesc")]
        public string FeeItemDesc { get; set; }

        [JsonProperty("feeType")]
        public long? FeeType { get; set; }

        [JsonProperty("refundable")]
        public bool? Refundable { get; set; }

        [JsonProperty("cmsFormula")]
        public string CmsFormula { get; set; }

        [JsonProperty("feeTypeDescription")]
        public string FeeTypeDescription { get; set; }

        [JsonProperty("feeItemTopicVOS")]
        public List<ResponseFeeItemTopic> FeeItemTopicVos { get; set; }
    }
}
