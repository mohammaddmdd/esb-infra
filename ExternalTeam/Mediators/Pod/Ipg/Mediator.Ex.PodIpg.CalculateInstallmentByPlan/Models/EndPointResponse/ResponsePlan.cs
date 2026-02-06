using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Modesl.EndPointResponse;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponsePlan
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("script")]
        public string Script { get; set; }
        [JsonProperty("contract")]
        public ResponseContract Contract { get; set; }
        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }
        [JsonProperty("creator")]
        public ResponseCreator Creator { get; set; }
        [JsonProperty("active")]
        public bool? Active { get; set; }
        [JsonProperty("interestRate")]
        public decimal? InterestRate { get; set; }
        [JsonProperty("penaltyScript")]
        public string penaltyScript { get; set; }
        [JsonProperty("cardAccountGroupCode")]
        public string CardAccountGroupCode { get; set; }
        [JsonProperty("default")]
        public bool? Default { get; set; }
    }
}
