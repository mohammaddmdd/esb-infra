
namespace Mediator.Ex.Hovita.Barat.GetToken.Models.SubModels
{
    public class RedisData
    {
        public string AccessToken { get; set; }
        public string ExpiresIn { get; set; }
        public long? RefreshExpiresIn { get; set; }
        public string TokenType { get; set; }
        public long? NotBeforePolicy { get; set; }
        public string Scope { get; set; }
    }
}
