using Mediator.Ex.FavaCar.Token.Models.SubModels;

namespace Mediator.Ex.FavaCar.Token.Models
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public static ResultData SetFromRedis(RedisData redisData)
        {
            if (redisData == null)
                return null;

            return new ResultData
            {
                AccessToken = !string.IsNullOrWhiteSpace(redisData.AccessToken) ? redisData.AccessToken : null,
            };
        }

        public static ResultData SetFromResponse(ResponseResult result)
        {
            if (result == null)
                return null;

            return new ResultData
            {
                AccessToken = result.AccessToken,
            };
        }
    }
}