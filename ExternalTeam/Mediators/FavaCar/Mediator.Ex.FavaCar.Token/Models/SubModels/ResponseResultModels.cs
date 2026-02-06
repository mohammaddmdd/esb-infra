using Newtonsoft.Json;

namespace Mediator.Ex.FavaCar.Token.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("accessToken")]
        public string AccessToken { get; set; }

        [JsonProperty("expireInSeconds")]
        public long? ExpireInSeconds { get; set; }
    }
}
