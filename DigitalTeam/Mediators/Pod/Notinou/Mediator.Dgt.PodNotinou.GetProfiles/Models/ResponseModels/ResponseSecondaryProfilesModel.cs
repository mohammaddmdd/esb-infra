using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Models.ResponseModels
{
    internal class ResponseSecondaryProfiles
    {
        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("secondaryId")]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType")]
        public string SecondaryIdType { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("contactInfo")]
        public List<ResponseSecondaryProfilesContactInfo> ContactInfo { get; set; }

        [JsonProperty("withPrimaryContactInfo")]
        public bool? WithPrimaryContactInfo { get; set; }

        [JsonProperty("roles")]
        public List<ResponseRole> Roles { get; set; }
    }
}