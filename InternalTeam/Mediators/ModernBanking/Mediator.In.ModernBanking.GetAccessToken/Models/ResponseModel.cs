using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.GetAccessToken.Models
{
    public class SuccessResponseModel
    {
        [JsonProperty("access_token")]
        public string Access_token { get; set; }
        [JsonProperty("expires_in")]
        public int Expires_in { get; set; }
        [JsonProperty("token_type")]
        public string Token_type { get; set; }
        [JsonProperty("destinationIban")]
        public string DestinationIban { get; set; }
        [JsonProperty("refresh_token")]
        public string Refresh_token { get; set; }
        [JsonProperty("scope")]
        public string Scope { get; set; }
    }
    public class UnsuccessResponseModel
    {
        [JsonProperty("error")]
        public string Error { get; set; }
        [JsonProperty("error_description")]
        public string Error_description { get; set; }
    }
}
