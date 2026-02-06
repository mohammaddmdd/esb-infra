using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Models.ResponseModels
{
    public class ResponseEvent
    {
        [JsonProperty("businessActivation")]
        public bool? BusinessActivation { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("eventName")]
        public string EventName { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("financialActivationState")]
        public string FinancialActivationState { get; set; }
    }
}
