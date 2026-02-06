using Newtonsoft.Json;
using Mediator.Ex.Wallet.PurchaseRegister.Models.SubModels;

namespace Mediator.Ex.Wallet.PurchaseRegister.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public MessageResponse Message { get; set; }
    }
}
