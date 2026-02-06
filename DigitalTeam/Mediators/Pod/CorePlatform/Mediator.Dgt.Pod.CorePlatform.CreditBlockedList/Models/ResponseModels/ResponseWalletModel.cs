using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResponseModels
{
    public class ResponseWallet
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
