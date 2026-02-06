using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.CreateCollateral.Models
{
    public class ErrorResponseModel
    {
        [JsonProperty(PropertyName = "title")]
        public string Title { get; set; }

        [JsonProperty(PropertyName = "status")]
        public int Status { get; set; }

        [JsonProperty(PropertyName = "errors")]
        public Dictionary<string, List<string>> Errors { get; set; }
    }
}
