using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResponseModels
{
    public class ResponseCurrencyTest
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}