namespace Mediator.Ex.Bpi.Insurance.Token.Models.SubModels
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public string TokenType { get; set; }        

        public long? ExpiresIn { get; set; }

        public string Scope { get; set; }

        public static ResultData SetFromResponse(Response response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                AccessToken = response.AccessToken,
                TokenType = response.TokenType,                
                ExpiresIn = response.ExpiresIn,
                Scope = response.Scope
            };
        }

        public static ResultData SetFromRedis(RedisData redisData)
        {
            if (redisData is null)
                return null;

            return new ResultData
            {
                AccessToken = redisData.AccessToken,
                TokenType = redisData.TokenType,                
                ExpiresIn = redisData.ExpiresIn,
                Scope = redisData.Scope
            };
        }
    }
}
