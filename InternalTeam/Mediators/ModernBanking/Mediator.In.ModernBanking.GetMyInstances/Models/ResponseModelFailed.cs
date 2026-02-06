using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.ModernBanking.GetMyInstances.Models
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
