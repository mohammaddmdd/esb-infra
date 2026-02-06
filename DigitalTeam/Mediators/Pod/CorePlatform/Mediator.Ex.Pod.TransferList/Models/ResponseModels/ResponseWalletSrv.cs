using Newtonsoft.Json;

namespace Mediator.Ex.Pod.TransferList.Models.ResponseModels
{
    public class ResponseWalletSrv
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}
