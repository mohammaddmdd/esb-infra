using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseFeeItemTopic
    {
        [JsonProperty("topicCode")]
        public string TopicCode { get; set; }

        [JsonProperty("priority")]
        public long? Priority { get; set; }

        [JsonProperty("percent")]
        public long? Percent { get; set; }
    }
}
