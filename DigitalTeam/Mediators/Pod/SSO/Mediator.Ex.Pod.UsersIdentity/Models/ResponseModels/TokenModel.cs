using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels
{
    public class ResponseToken
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("access_token_expiry")]
        public long? AccessTokenExpiry { get; set; }

        [JsonProperty("id_token")]
        public string IdToken { get; set; }

        [JsonProperty("refreshToken")]
        public string RefreshToken { get; set; }
    }
}
