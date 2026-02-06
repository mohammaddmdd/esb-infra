namespace Mediator.Ex.Sitaad.Military.Token.Models.SubModels
{
    public class RedisData
    {
        public string AccessToken { get; set; }
        
        public string TokenType { get; set; }
        
        public long? ExpiresIn { get; set; }
        
        public string Scope { get; set; }

        public static RedisData Set(Data data)
        {
            if (data is null)
                return null;

            return new RedisData
            {
                AccessToken = data.AccessToken,
                ExpiresIn = data.ExpiresIn,
                Scope = data.Scope,
                TokenType = data.TokenType
            };
        }
    }
}
