using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models.ResponseModels
{
    public class ResponseContentTest
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryProfileCount")]
        public long? SecondaryProfileCount { get; set; }

        [JsonProperty("secondaryProfiles")]
        public List<ResponseSecondaryProfilesTest> SecondaryProfiles { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}