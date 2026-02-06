using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.GetLoginOtp.Models
{
    public class ErrorResponseModel
    {
        [JsonProperty("validations")]
        public Validations Validations { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
        
        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class Validations
    {
        [JsonProperty("input.ReturnMode")]
        public string[] InputReturnMode { get; set; }
    }
}
