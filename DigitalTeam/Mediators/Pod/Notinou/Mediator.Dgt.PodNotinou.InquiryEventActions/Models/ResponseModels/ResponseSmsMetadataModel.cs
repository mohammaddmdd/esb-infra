using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels
{
    public class ResponseSmsMetadata
    {
        [JsonProperty("sendToChat")]
        public bool? SendToChat { get; set; }

        [JsonProperty("applyDistribution")]
        public bool? ApplyDistribution { get; set; }
    }
}
