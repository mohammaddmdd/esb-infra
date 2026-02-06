using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResponseModels
{
    public class ResponseSecondaryProfile
    {
        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("secondaryId")]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType")]
        public string SecondaryIdType { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("mobile")]
        public List<string> Mobile { get; set; }
    }
}
