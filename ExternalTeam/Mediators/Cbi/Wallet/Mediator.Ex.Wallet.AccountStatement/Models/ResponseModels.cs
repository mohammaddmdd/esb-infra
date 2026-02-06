using Newtonsoft.Json;
using Mediator.Ex.Wallet.AccountStatement.Models.SubModels;

namespace Mediator.Ex.Wallet.AccountStatement.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }
}
