using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PrepareDeCharge.Models.SubModels
{
    public class Output
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }
    }
}
