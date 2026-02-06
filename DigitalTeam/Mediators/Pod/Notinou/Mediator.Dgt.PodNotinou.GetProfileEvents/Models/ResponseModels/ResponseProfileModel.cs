using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels
{
    public class ResponseProfile
    {
        [JsonProperty("insertTime")]
        public long? InsertTime { get; set; }

        [JsonProperty("conditions")]
        public List<ResponseCondition> Conditions { get; set; }

        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryId")]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType")]
        public string SecondaryIdType { get; set; }
    }
}
