using Newtonsoft.Json;
using Mediator.Ex.Wallet.TransferComplete.Models.SubModels;

namespace Mediator.Ex.Wallet.TransferComplete.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }
}
