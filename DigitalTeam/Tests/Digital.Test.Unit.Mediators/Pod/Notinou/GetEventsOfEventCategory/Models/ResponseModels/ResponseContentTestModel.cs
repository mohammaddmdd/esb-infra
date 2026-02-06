using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models.ResponseModels
{
    public class ResponseContentTest
    {
        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryId")]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType")]
        public string SecondaryIdType { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("events")]
        public List<ResponseEventTest> Events { get; set; }

        [JsonProperty("totalEvent")]
        public long? TotalEvent { get; set; }
    }
}
