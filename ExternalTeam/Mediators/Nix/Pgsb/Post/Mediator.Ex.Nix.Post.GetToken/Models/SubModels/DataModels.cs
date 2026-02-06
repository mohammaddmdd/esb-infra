using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Post.GetToken.Models.SubModels
{
    public class Data
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("expires_in")]
        public long? ExpiresIn { get; set; }        
    }    
}
