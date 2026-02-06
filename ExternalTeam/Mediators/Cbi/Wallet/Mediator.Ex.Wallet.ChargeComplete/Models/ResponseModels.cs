using Newtonsoft.Json;
using Mediator.Ex.Wallet.ChargeComplete.Models.SubModels;

namespace Mediator.Ex.Wallet.ChargeComplete.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }
}
