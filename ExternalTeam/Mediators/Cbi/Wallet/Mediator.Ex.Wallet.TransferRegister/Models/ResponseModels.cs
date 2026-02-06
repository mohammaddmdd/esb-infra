using Newtonsoft.Json;
using Mediator.Ex.Wallet.TransferRegister.Models.SubModels;

namespace Mediator.Ex.Wallet.TransferRegister.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }
}
