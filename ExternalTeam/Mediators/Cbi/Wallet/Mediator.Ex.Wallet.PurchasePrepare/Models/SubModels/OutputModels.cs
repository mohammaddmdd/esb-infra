using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PurchasePrepare.Models.SubModels
{
    public class Output
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }
    }
}
