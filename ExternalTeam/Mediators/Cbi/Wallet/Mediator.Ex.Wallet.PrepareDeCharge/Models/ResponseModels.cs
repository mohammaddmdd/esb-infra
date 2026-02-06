using Newtonsoft.Json;
using Mediator.Ex.Wallet.PrepareDeCharge.Models.SubModels;

namespace Mediator.Ex.Wallet.PrepareDeCharge.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }
}
