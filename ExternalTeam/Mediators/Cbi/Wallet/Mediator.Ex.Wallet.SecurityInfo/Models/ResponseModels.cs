
using Mediator.Ex.Wallet.SecurityInfo.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.SecurityInfo.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public MessageResponse Message { get; set; }
    }
}
