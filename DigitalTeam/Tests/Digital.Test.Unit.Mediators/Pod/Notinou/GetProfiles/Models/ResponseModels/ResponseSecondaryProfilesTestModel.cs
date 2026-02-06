using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models.ResponseModels
{
    public class ResponseSecondaryProfilesTest
    {
        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("secondaryId")]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType")]
        public string SecondaryIdType { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}