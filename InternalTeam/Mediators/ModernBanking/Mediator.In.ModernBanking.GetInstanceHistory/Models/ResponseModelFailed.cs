using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetInstanceHistory.Models
{
    public class ResponseModelFailed
    {
        [JsonProperty("validations")]
        public Dictionary<string, List<string>> Validations { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
