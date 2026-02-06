using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResponseModels
{
    public class ResponseContactInfoTest
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("inherited")]
        public bool? Inherited { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("originLevel")]
        public string OriginLevel { get; set; }

        [JsonProperty("ssoId")]
        public long? SsoId { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}
