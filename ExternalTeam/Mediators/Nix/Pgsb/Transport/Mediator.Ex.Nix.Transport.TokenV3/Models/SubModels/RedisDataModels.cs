namespace Mediator.Ex.Nix.Transport.TokenV3.Models.SubModels
{
    public class RedisData
    {
        public string AccessToken { get; set; }

        public long? ExpiresIn { get; set; }

        public string TokenType { get; set; }

        public string Scope { get; set; }

        public string RefreshToken { get; set; }
    }
}
