using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.TransferPrepare.Models.SubModels
{
    public class OutPut
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }
    }
}
