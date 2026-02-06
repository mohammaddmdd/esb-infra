using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResponseModels
{
    public class EventProfileResponse
    {
        [JsonProperty("businessActivation")]
        public bool? BusinessActivation { get; set; }

        [JsonProperty("conditions")]
        public List<EventProfileConditionResonse> Conditions { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("mobile")]
        public List<string> Mobile { get; set; }

        [JsonProperty("insertTime")]
        public long? InsertTime { get; set; }

        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryId")]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType")]
        public string SecondaryIdType { get; set; }

        [JsonProperty("ssoId")]
        public long? SsoId { get; set; }
    }
}
