using System;

namespace Mediator.Ex.Safteh.Token.Models
{
    public class ResultData
    {
        public string Token { get; set; }

        public string Dto { get; set; }

        internal static ResultData SetRedisData(RedisData redisData)
        {
            if (redisData == null)
                return null;

            return new ResultData
            {
                Token = !string.IsNullOrWhiteSpace(redisData.Token) ? redisData.Token : null,
                Dto = !String.IsNullOrEmpty(redisData.Dto) ? redisData.Dto : null
            };
        }
    }
}