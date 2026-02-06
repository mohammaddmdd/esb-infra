using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseDebitState
    {
        [JsonProperty("state")]
        public long? State { get; set; }

        [JsonProperty("cycleType")]
        public long? CycleType { get; set; }

        [JsonProperty("cycleCount")]
        public long? CycleCount { get; set; }

        [JsonProperty("topicCode")]
        public string TopicCode { get; set; }
    }
}
