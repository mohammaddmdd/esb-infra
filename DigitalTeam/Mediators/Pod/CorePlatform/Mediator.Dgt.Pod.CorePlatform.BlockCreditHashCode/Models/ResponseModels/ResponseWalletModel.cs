using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels
{
    public class ResponseWallet
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
