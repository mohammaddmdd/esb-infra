namespace Mediator.Ex.Nix.Fida.GetToken.Models.SubModels
{
    public class RedisData
    {
        public string AccessToken { get; set; }

        public string TokenType { get; set; }

        public long? ExpiresIn { get; set; }

        public string Issued { get; set; }

        public string Expires { get; set; }

        public string TraceId { get; set; }

        public static RedisData Set(Data data, string traceId = null)
        {
            if (data is null)
                return null;

            return new RedisData
            {
                AccessToken = data.AccessToken,
                ExpiresIn = data.ExpiresIn,
                Issued = data.Issued,
                Expires = data.Expires,
                TokenType = data.TokenType,
                TraceId = traceId
            };
        }
    }
}
