using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Models.SubModels
{
    public class InquiryResult
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
