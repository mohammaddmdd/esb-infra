using Newtonsoft.Json;
using Mediator.Ex.Wallet.CompleteDeCharge.Models.SubModels;

namespace Mediator.Ex.Wallet.CompleteDeCharge.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }        
}
