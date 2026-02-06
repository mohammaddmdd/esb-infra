using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.SSO.ChangeModernUserAccessStatus.Models
{
    public class ResponseModel
    {
        [JsonProperty("successful")]
        public bool Successful { get; set; }
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("time")]
        public string Time { get; set; }
    }
}
