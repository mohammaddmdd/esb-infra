
namespace Mediator.Ex.Karafarin.CreateAuthenticationToken.Models.SubModels
{
    public class ResultData
    {
        public long? Expiration { get; set; }
        public string ExpirationStr { get; set; }
        public string Token { get; set; }
        public static ResultData Create(Response response)
        {
            if (response is null) 
                return null;

            return new ResultData
            {
                Expiration = response.Expiration,
                ExpirationStr = response.ExpirationStr,
                Token = response.JwtToken
            };
        }
        public static ResultData CreateFromRedis(RedisData redisData)
        {
            if (redisData is null)
                return null;

            return new ResultData
            {
                Expiration = redisData.Expiration,
                ExpirationStr = redisData.ExpirationStr,
                Token = redisData.JwtToken
            };
        }
    }
}
