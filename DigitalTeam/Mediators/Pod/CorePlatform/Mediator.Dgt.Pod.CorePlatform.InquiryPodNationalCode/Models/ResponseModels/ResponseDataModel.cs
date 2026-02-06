using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Models.ResponseModels
{
    public class ResponseData
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("relationType")]
        public string RelationType { get; set; }

    }
}
