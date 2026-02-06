using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.GetLoginOtp.Models
{
    public class ResponseModel
    {
        [JsonProperty("otp")]
        public string Otp { get; set; }
    }
}
