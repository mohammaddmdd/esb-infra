using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Ex.Sitaad.Barat.Token.Models.SubModels
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public string TokenType { get; set; }

        public long? ExpiresIn { get; set; }

        public string Scope { get; set; }

        public string RefreshExpiresIn { get; set; }

        public string NotBeforePolicy { get; set; }

        public static ResultData SetFromResponse(InnerData data)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                AccessToken = data.AccessToken,
                TokenType = data.TokenType,
                ExpiresIn = data.ExpiresIn?.ToSafeLong(),
                Scope = data.Scope,
                RefreshExpiresIn = data.RefreshExpiresIn,
                NotBeforePolicy = data.NotBeforePolicy,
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
                Scope = redisData.Scope,
                RefreshExpiresIn = redisData.RefreshExpiresIn,
                NotBeforePolicy = redisData.NotBeforePolicy,
            };
        }
    }
}
