using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CancelIssueInterestDocument.Models.ResponseModels
{
    public class ResponseCurrency
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}