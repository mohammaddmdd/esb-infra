using Newtonsoft.Json;
using Mediator.Ex.Wallet.PurchaseComplete.Models.SubModels;

namespace Mediator.Ex.Wallet.PurchaseComplete.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }
}
