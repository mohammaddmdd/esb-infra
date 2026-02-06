using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Ex.Sitaad.Barat.Token.Models
{
    public class OutputRequest
    {
        [JsonProperty("client_id")]
        public string ClientId { get; set; }

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }

        [JsonProperty("grant_type")]
        public string GrantType { get; set; }

        public static OutputRequest Create(string grantType, string clientId, string clientSecret)
        {
            if (string.IsNullOrWhiteSpace(grantType) || string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
                return null;

            return new OutputRequest
            {
                ClientId = clientId,
                ClientSecret = clientSecret,
                GrantType = grantType
            };
        }
    }
}
