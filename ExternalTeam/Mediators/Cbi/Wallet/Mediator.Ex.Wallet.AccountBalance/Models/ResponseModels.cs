using Newtonsoft.Json;
using Mediator.Ex.Wallet.AccountBalance.Models.SubModels;

namespace Mediator.Ex.Wallet.AccountBalance.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public MessageResponse Message { get; set; }
    }
}
