using Newtonsoft.Json;
using Mediator.Ex.Wallet.PurchasePrepare.Models.SubModels;

namespace Mediator.Ex.Wallet.PurchasePrepare.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }
}
