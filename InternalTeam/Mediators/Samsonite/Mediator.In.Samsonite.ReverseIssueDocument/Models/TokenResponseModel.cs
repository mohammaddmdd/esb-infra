using Newtonsoft.Json;

namespace Mediator.In.Samsonite.ReverseIssueDocument.Models
{
    public class TokenResponseModel
    {

        public TokenResutModel ResultData { get; set; }

    }

    public class TokenResutModel
    {
        public string AccessToken { get; set; }

    }
}
