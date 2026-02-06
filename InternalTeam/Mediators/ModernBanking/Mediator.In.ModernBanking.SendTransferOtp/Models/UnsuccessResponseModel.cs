using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.SendTransferOtp.Models
{
    public class UnsuccessResponseModel
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("validations")]
        public Dictionary<string, List<string>> Validations { get; set; }
    }
    
}
