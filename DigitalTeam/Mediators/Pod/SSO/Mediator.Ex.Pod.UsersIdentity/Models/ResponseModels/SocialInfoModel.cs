using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels
{
    public class ResponseSocialInfo
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("tokens")]
        public ResponseToken Tokens { get; set; }

        [JsonProperty("main")]
        public bool? Main { get; set; }

        [JsonProperty("timestamp")]
        public long? Timestamp { get; set; }

        [JsonProperty("bpiProfile")]
        public ResponseBpiProfile BpiProfile { get; set; } 

        [JsonProperty("podProfile")]
        public ResponsePodProfile PodProfile { get; set; }
    }
}
