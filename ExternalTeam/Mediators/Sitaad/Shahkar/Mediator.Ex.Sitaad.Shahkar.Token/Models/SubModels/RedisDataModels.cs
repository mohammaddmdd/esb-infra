namespace Mediator.Ex.Sitaad.Shahkar.Token.Models.SubModels
{
    public class RedisData
    {
        public string AccessToken { get; set; }
        
        public string TokenType { get; set; }
        
        public string RefreshToken { get; set; }
        
        public long? ExpiresIn { get; set; }
        
        public string Scope { get; set; }

        public static RedisData Set(Response response)
        {
            if (response is null)
                return null;

            return new RedisData
            {
                AccessToken =  response.AccessToken ,
                ExpiresIn = response.ExpiresIn,
                Scope = response.Scope ,
                TokenType = response.TokenType ,
                RefreshToken = response.RefreshToken
            };
        }
    }
}
