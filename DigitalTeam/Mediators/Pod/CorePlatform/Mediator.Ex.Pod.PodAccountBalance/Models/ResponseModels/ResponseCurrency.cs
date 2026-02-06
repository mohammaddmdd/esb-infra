using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodAccountBalance.ResponseModels
{
    public class ResponseCurrency
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}
