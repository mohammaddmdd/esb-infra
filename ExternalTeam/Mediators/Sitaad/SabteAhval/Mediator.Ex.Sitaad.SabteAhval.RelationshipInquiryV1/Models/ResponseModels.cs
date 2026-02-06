using Newtonsoft.Json;
using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Models.SubModels;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public InquiryResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
