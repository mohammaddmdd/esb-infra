using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.ReverseMandateTransaction.Models
{
    public class ResponseModelFailed
    {
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("errors")]
        public Dictionary<string, List<string>> Errors { get; set; }

    
    }
 
}
 