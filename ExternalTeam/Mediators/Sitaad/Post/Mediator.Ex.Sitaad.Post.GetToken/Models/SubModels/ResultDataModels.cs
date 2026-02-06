
namespace Mediator.Ex.Sitaad.Post.GetToken.Models.SubModels
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public string TokenType { get; set; }

        public long? ExpiresIn { get; set; }

        public static ResultData Create(Data response)
        {
            if (response is null)
                return null;

            return new ResultData 
            { 
                AccessToken = response.AccessToken, 
                ExpiresIn = response.ExpiresIn, 
                TokenType = response.TokenType
            };
        }

        public static ResultData Create(RedisData redisData)
        {
            if (redisData is null)
                return null;

            return new ResultData
            {
                AccessToken = redisData.AccessToken,
                ExpiresIn = redisData.ExpiresIn,
                TokenType = redisData.TokenType
            };
        }
    }
}
