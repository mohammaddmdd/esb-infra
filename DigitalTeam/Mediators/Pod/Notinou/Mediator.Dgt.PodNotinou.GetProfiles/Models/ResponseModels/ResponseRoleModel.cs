using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Models.ResponseModels
{
    internal class ResponseRole
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("ownerSsoId")]
        public long? OwnerSsoId { get; set; }
    }
}
