using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels
{
    public class ResponseCustomerEducation
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("educationId")]
        public long? EducationId { get; set; }
    }
}
