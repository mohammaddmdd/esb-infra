using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Models.SubModels
{
    public class Data
    {
        [JsonProperty("status")]
        public string Status { get; set; }
        
        [JsonProperty("errors")]
        public string Errors { get; set; }

        [JsonProperty("payload")]
        public List<PersonInfoResponse> Payload { get; set; }
    }
}
