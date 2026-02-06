using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models.ResponseModels
{
    public class ResponseContentTest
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
        public List<ResponseActionTest> Actions { get; set; }
    }
}
