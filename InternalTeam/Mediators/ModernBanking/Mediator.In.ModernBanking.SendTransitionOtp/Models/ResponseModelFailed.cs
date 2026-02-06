using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.SendTransitionOtp.Models
{
    public class ResponseModelFailed
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}