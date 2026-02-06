using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.GetToken.Models
{
    public class OutputRequest
    {        
        [JsonProperty("client_id")]
        public string ClientId { get; set; }
        
        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }
        
        [JsonProperty("grant_type")]
        public string GrantType { get; set; }

        internal static OutputRequest Set(string clientId, string clientSecret, string grantType)
        {
            return new OutputRequest
            {
               ClientId = clientId,
               ClientSecret = clientSecret,
               GrantType = grantType
            };
        }
    }
}

