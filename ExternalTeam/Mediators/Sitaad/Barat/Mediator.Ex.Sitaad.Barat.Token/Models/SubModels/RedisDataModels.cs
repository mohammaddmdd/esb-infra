using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Ex.Sitaad.Barat.Token.Models.SubModels
{
    public class RedisData
    {
        public string AccessToken { get; set; }

        public string TokenType { get; set; }

        public long? ExpiresIn { get; set; }

        public string Scope { get; set; }

        public string RefreshExpiresIn { get; set; }

        public string NotBeforePolicy { get; set; }

        public static RedisData Set(InnerData data)
        {
            if (data is null)
                return null;

            return new RedisData
            {
                AccessToken = data.AccessToken,
                ExpiresIn = data.ExpiresIn?.ToSafeLong(),
                Scope = data.Scope,
                TokenType = data.TokenType,
                RefreshExpiresIn = data.RefreshExpiresIn,
                NotBeforePolicy = data.NotBeforePolicy,
            };
        }
    }
}
