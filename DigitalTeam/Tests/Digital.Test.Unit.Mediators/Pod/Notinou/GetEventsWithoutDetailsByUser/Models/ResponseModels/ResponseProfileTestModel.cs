using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models.ResponseModels
{
    public class ResponseProfileTest
    {
        [JsonProperty("businessActivation")]
        public bool? BusinessActivation { get; set; }

        [JsonProperty("contactInfo")]
        public List<ResponseContactInfoTest> ContactInfo { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryId")]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType")]
        public string SecondaryIdType { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}