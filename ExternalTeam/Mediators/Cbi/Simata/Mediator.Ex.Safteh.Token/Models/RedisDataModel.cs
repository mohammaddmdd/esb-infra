using System;

namespace Mediator.Ex.Safteh.Token.Models
{
    public class RedisData
    {
        public string Token { get; set; }

        public string Dto { get; set; }

        public static RedisData Set(Response response)
        {
            if (response == null || response.Info == null)
                return null;

            return new RedisData
            {
                Token = !string.IsNullOrWhiteSpace(response.Info?.Token) ? response.Info.Token : null,
                Dto = !string.IsNullOrWhiteSpace(response.Info?.Dto) ? response.Info.Dto : null
            };
        }
    }
}
