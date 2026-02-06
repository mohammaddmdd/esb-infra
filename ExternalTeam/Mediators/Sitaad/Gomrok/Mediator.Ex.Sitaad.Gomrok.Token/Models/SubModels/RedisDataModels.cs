namespace Mediator.Ex.Sitaad.Gomrok.Token.Models.SubModels
{
    public class RedisData
    {
        public string AccessToken { get; set; }
        public string TokenType { get; set; }        
        public string RefreshToken { get; set; }        
        public string ExpiresIn { get; set; }        
        public string Scope { get; set; }
    }
}
