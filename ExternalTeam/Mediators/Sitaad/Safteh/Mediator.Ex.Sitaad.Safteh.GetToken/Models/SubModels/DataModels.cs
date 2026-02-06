using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.GetToken.Models.SubModels
{

    public class Data
    {
        [JsonProperty("result")]
        public InnerResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }

    public class InnerData
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("expires_in")]
        public string ExpiresIn { get; set; }

        [JsonProperty("refresh_expires_in")]
        public long? RefreshExpiresIn { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("not-before-policy")]
        public long? NotBeforePolicy { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }
    }
}
