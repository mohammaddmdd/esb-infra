using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PurchasePrepare.Models.SubModels
{
    public class ResultSet
    {
        [JsonProperty("output")]
        public Output Output { get; set; }
    }
}
