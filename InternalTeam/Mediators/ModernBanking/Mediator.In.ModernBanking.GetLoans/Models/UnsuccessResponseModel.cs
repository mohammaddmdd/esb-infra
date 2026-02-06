using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.GetLoans.Models
{
    public class UnsuccessResponseModel
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
