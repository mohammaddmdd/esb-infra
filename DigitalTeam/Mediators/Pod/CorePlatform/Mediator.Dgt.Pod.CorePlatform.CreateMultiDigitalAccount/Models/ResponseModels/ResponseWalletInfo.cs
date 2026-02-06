using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models.ResponseModels
{
    public class ResponseWallet
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}