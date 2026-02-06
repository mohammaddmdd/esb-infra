namespace Mediator.Ex.Sitaad.Military.Token.Models.SubModels
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public string TokenType { get; set; }

        public long? ExpiresIn { get; set; }

        public string Scope { get; set; }

        public static ResultData SetFromResponse(Data data)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                AccessToken = data.AccessToken,
                TokenType = data.TokenType,
                ExpiresIn = data.ExpiresIn,
                Scope = data.Scope
            };
        }

        public static ResultData SetFromRedis(RedisData redisData)
        {
            if (redisData is null)
                return null;

            return new ResultData
            {
                AccessToken = redisData.AccessToken,
                ExpiresIn = redisData.ExpiresIn,
                TokenType = redisData.TokenType,
                Scope = redisData.Scope
            };
        }        
    }
}
