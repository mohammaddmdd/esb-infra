using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels
{
    public class ResponseThingProfile
    {
        [JsonProperty("relatedUser")]
        public ResponseRelatedUser RelatedUser { get; set; }

        [JsonProperty("owner")]
        public ResponseOwner Owner { get; set; }

        [JsonProperty("creator")]
        public ResponseCreator Creator { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("metadata")]
        public string Metadata { get; set; }
    }
}