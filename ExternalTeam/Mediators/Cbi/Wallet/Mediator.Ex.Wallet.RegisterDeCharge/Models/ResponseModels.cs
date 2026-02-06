using Newtonsoft.Json;
using Mediator.Ex.Wallet.RegisterDeCharge.Models.SubModels;

namespace Mediator.Ex.Wallet.RegisterDeCharge.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public MessageResponse Message { get; set; }
    }
}
