namespace Mediator.Ex.Hovita.Barat.GetToken.Models.SubModels
{
    public class ResultData
    {
        public string AccessToken { get; set; }
        public string ExpiresIn { get; set; }

        public long? RefreshExpiresIn { get; set; }

        public string TokenType { get; set; }

        public long? NotBeforePolicy { get; set; }

        public string Scope { get; set; }
        public static ResultData Create(Response response)
        {
            if (response is null || string.IsNullOrWhiteSpace(response.AccessToken))
                return null;

            return new ResultData
            {
                AccessToken = response.AccessToken,
                ExpiresIn = response.ExpiresIn,
                NotBeforePolicy = response.NotBeforePolicy,
                RefreshExpiresIn = response.RefreshExpiresIn,
                Scope = response.Scope,
                TokenType = response.TokenType
            };
        }
        public static ResultData Create(RedisData redisData)
        {
            if (redisData is null || string.IsNullOrWhiteSpace(redisData.AccessToken))
                return null;

            return new ResultData
            {
                AccessToken = redisData.AccessToken,
                ExpiresIn = redisData.ExpiresIn,
                NotBeforePolicy = redisData.NotBeforePolicy,
                RefreshExpiresIn = redisData.RefreshExpiresIn,
                Scope = redisData.Scope,
                TokenType = redisData.TokenType
            };
        }
    }
}
