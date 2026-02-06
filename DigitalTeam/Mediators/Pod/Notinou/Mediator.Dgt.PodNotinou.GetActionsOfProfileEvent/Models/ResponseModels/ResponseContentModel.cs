using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models.ResponseModels
{
    internal class ResponseContent
    {
        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryId")]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType")]
        public string SecondaryIdType { get; set; }

        [JsonProperty("actionCount")]
        public long? ActionCount { get; set; }

        [JsonProperty("actions")]
        public List<ResponseAction> Actions { get; set; }
    }
}
