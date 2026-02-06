using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PrepareDeCharge.Models.SubModels
{
    public class ResultSet
    {
        [JsonProperty("output")]
        public Output Output { get; set; }
    }
}
