using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.ModernBanking.GetMyDesigns.Models
{
    public class ResponseModelFailed
    {
        [JsonProperty("validations")]
        public object Validations { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
    
}
