using Mediator.Ex.Wallet.ChargeRegister.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.ChargeRegister.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }        
}
