using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.AddAgents.Models
{
    public class FailedResponseModel
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("errors")]
        public Dictionary<string, List<string>> Errors { get; set; }
    }
}
