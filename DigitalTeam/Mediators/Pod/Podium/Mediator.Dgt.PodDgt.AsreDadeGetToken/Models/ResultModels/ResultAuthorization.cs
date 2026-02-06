
namespace Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResultModels
{
    public class ResultAuthorization
    {
        public string TokenType { get; set; }

        public string AccessToken { get; set; }

        public long? ExpirationTime { get; set; }

    }
}
