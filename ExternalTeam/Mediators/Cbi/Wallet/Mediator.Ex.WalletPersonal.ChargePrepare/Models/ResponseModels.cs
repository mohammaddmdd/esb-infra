using Mediator.Ex.WalletPersonal.ChargePrepare.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.ChargePrepare.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }
}
