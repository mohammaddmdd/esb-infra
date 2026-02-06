using Mediator.Ex.Sitaad.Safteh.GetToken.Models;

namespace Mediator.Ex.Sitaad.Safteh.GetToken.Models.SubModels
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
            if (response is null || string.IsNullOrWhiteSpace(response.Result?.Data?.Result?.Data?.AccessToken))
                return null;

            return new ResultData
            {
                AccessToken = response.Result.Data.Result.Data.AccessToken,
                ExpiresIn = response.Result.Data.Result.Data.ExpiresIn,
                NotBeforePolicy = response.Result.Data.Result.Data.NotBeforePolicy,
                RefreshExpiresIn = response.Result.Data.Result.Data.RefreshExpiresIn,
                Scope = response.Result.Data.Result.Data.Scope,
                TokenType = response.Result.Data.Result.Data.TokenType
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

