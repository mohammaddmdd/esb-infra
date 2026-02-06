using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.TransferPrepare.Models.SubModels
{
    public class ResultSet
    {
        [JsonProperty("output")]

        public OutPut Output { get; set; }
    }
}
