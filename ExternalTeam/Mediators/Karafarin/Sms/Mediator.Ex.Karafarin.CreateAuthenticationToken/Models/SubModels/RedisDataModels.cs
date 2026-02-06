
namespace Mediator.Ex.Karafarin.CreateAuthenticationToken.Models.SubModels
{
    public class RedisData
    {
        public string JwtToken { get; set; }
        public long? Expiration { get; set; }
        public string ExpirationStr { get; set; }

        public static RedisData Create(Response response)
        {
            if (response is null)
                return null;

            return new RedisData
            {
                JwtToken = !string.IsNullOrWhiteSpace(response.JwtToken) ? response.JwtToken : null,
                Expiration = response.Expiration,
                ExpirationStr = response.ExpirationStr
            };
        }
    }
}
