using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.ChargePrepare.Models.SubModels
{
    public class ResponseOutput
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }
    }
}
