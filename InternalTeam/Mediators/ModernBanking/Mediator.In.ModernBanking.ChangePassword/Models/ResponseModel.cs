using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.ChangePassword.Models
{
    public class UnsuccessResponseModel
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
