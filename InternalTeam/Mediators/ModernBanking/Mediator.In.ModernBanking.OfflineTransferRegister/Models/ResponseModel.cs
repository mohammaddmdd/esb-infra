using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.OfflineTransferRegister.Models
{
    public class ResponseModel
    {
        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }
        [JsonProperty("creationDateTime")]
        public string CreationDateTime { get; set; }
        [JsonProperty("id")]
        public string Id { get; set; }
    }
    public class ErrorResponseModel
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("detail")]
        public string Detail { get; set; }
        [JsonProperty("errors")]
        public Dictionary<string, List<string>> Errors { get; set; }
    }
}
