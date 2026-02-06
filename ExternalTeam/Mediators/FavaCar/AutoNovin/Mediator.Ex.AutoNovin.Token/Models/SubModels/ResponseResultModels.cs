using Newtonsoft.Json;

namespace Mediator.Ex.AutoNovin.Token.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("accessToken")]
        public string AccessToken { get; set; }

        [JsonProperty("encryptedAccessToken")]
        public string EncryptedAccessToken { get; set; }

        [JsonProperty("expireInSeconds")]
        public int? ExpireInSeconds { get; set; }

        [JsonProperty("userId")]
        public int? UserId { get; set; }
    }
}
