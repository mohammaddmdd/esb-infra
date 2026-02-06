using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.AccountLogin.Models.SubModels
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }

        public static ResultData Set(ResponseData response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                AccessToken = response.AccessToken,
                RefreshToken = response.RefreshToken,
            };
        }

        public static ResultData Set(CacheRedis cacheRedis)
        {
            if (cacheRedis is null)
                return null;

            return new ResultData
            {
                AccessToken = cacheRedis.AccessToken,
                RefreshToken = cacheRedis.RefreshToken,
            };
        }
    }

    public class ResponseData
    {
        [JsonProperty("accessToken")]
        public string AccessToken { get; set; }

        [JsonProperty("refreshToken")]
        public string RefreshToken { get; set; }
    }
}
