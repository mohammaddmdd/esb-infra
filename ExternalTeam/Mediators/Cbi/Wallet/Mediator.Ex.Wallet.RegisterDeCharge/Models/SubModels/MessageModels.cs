using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.RegisterDeCharge.Models.SubModels
{
    public class MessageResponse
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }
    }
}
