using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models.ResponseModels
{
    public class ResponseBlock
    {
        [JsonProperty("blockedIdentities")]
        public ResponseBlockedIdentity BlockedIdentities { get; set; }

        [JsonProperty("performer")]
        public ResponsePerformer Performer { get; set; }

        [JsonProperty("blockedUser")]
        public ResponseBlockedUser BlockedUser { get; set; }

        [JsonProperty("actionType")]
        public string ActionType { get; set; }

        [JsonProperty("lastUpdate")]
        public long? LastUpdate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}