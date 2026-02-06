using Newtonsoft.Json;

namespace MMediator.Dgt.Pod.CorePlatform.CancelIssueDocument.Models.ResponseModels
{
    public class ResponseCurrency
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}
