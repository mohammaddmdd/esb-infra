namespace Mediator.Ex.Nix.Fida.GetToken.Models.SubModels
{
    public class ResultData
    {
        public string AccessToken { get; set; }

        public string TokenType { get; set; }

        public long? ExpiresIn { get; set; }

        public string Issued { get; set; }

        public string Expires { get; set; }

        public string TraceId { get; set; }

        public static ResultData SetFromResponse(Data data, string traceId = null)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                AccessToken = data.AccessToken,
                TokenType = data.TokenType,
                ExpiresIn = data.ExpiresIn,
                Expires = data.Expires,
                Issued = data.Issued,
                TraceId = traceId
            };
        }

        public static ResultData SetFromRedis(RedisData redisData)
        {
            if (redisData is null)
                return null;

            return new ResultData
            {
                AccessToken = redisData.AccessToken,
                TokenType = redisData.TokenType,
                ExpiresIn = redisData.ExpiresIn,
                Expires = redisData.Expires,
                Issued = redisData.Issued,
                TraceId = redisData.TraceId
            };
        }
    }
}
