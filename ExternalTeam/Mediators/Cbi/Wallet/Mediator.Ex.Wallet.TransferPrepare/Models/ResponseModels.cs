
using Mediator.Ex.Wallet.TransferPrepare.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.TransferPrepare.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public MessageResponse Message { get; set; }
    }
}
