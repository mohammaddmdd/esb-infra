using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResponseModels
{
    public class ResponseUserProfileWithSecondaryList
    {
        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryProfileCount")]
        public long? SecondaryProfileCount { get; set; }

        [JsonProperty("secondaryProfiles")]
        public List<ResponseSecondaryProfile> SecondaryProfiles { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("mobile")]
        public List<string> Mobile { get; set; }
    }
}
