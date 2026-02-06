using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResponseModels
{
    public class ResponseContentTest
    {
        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("categories")]
        public List<ResponseCategoryTest> Categories { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("profiles")]
        public List<ResponseProfileTest> Profiles { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}
