using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.CreateUser.Models
{
    public class ResponseModel
    {
        [JsonProperty("password")]
        public string Password { get; set; }
    }

    public class UnsuccessResponseModel
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
