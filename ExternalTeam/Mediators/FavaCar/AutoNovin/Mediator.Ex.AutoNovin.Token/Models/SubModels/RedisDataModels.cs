using Mediator.Ex.AutoNovin.Token.Models;

namespace Mediator.Ex.AutoNovin.Token.Models.SubModels
{
    public class RedisData
    {
        public string AccessToken { get; set; }
        public long? ExpireInSeconds { get; set; }

        public static RedisData Set(Response response)
        {
            if (response?.Result == null)
                return null;

            return new RedisData
            {
                AccessToken = !string.IsNullOrWhiteSpace(response.Result.AccessToken) ? response.Result.AccessToken : null,
                ExpireInSeconds = response.Result.ExpireInSeconds
            };
        }
    }
}
