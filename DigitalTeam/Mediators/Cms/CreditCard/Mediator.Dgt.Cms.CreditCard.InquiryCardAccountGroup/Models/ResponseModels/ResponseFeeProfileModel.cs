using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseFeeProfile
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("enabled")]
        public bool? Enabled { get; set; }

        [JsonProperty("applyDate")]
        public string ApplyDate { get; set; }

        [JsonProperty("expirationDate")]
        public string ExpirationDate { get; set; }

        [JsonProperty("feeItemValueObjects")]
        public List<ResponseFeeItem> FeeItemValueObjects { get; set; }

        [JsonProperty("ownerType")]
        public long? OwnerType { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }
    }
}
