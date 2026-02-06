using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Models.ResponseModels
{
    internal class ResponseContent
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryProfileCount")]
        public long? SecondaryProfileCount { get; set; }

        [JsonProperty("secondaryProfiles")]
        public List<ResponseSecondaryProfiles> SecondaryProfiles { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("contactInfo")]
        public List<ResponseContactInfo> ContactInfo { get; set; }

        [JsonProperty("withPrimaryContactInfo")]
        public bool? WithPrimaryContactInfo { get; set; }

        [JsonProperty("roles")]
        public List<ResponseRole> Roles { get; set; }
        
    }
}