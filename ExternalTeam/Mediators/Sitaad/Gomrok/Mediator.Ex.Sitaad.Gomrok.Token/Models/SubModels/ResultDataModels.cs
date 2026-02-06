namespace Mediator.Ex.Sitaad.Gomrok.Token.Models.SubModels
{
    public class ResultData
    {
        public string AccessToken { get; set; }
        public string TokenType { get; set; }
        public string RefreshToken { get; set; }
        public string ExpiresIn { get; set; }
        public string Scope { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null || string.IsNullOrWhiteSpace(response.AccessToken))
                return null;

            return new ResultData
            {
                AccessToken = response.AccessToken,
                TokenType = response.TokenType,
                RefreshToken = response.RefreshToken,
                ExpiresIn = response.ExpiresIn,
                Scope = response.Scope,
            };
        }

        public static ResultData Create(RedisData redisData)
        {
            if (redisData is null || string.IsNullOrWhiteSpace(redisData.AccessToken))
                return null;

            return new ResultData
            {
                AccessToken = redisData.AccessToken,
                TokenType = redisData.TokenType,
                RefreshToken = redisData.RefreshToken,
                ExpiresIn = redisData.ExpiresIn,
                Scope = redisData.Scope,
            };
        }
    }
}
