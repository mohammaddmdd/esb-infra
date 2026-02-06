using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResponseModels
{
    internal class ResponseContent
    {
        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("categories")]
        public List<ResponseCategory> Categories { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("profiles")]
        public List<ResponseProfile> Profiles { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}