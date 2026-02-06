using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.TransactionCeilingInfo.Models
{
    public class FailedResponseModel
    {
        [JsonProperty("validations")]
        public Dictionary<string, List<string>> Validations { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
