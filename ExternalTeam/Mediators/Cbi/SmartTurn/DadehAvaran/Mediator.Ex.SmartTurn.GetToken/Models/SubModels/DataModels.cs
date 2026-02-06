using Newtonsoft.Json;

namespace Mediator.Ex.SmartTurn.GetToken.Models.SubModels
{
    public class Data
    {
        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("refreshToken")]
        public string RefreshToken { get; set; }

        [JsonProperty("expireTime")]
        public long? ExpireTime { get; set; }        
    }
}
