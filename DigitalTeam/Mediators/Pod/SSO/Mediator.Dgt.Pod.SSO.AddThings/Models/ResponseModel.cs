using Mediator.Dgt.Pod.SSO.AddThings.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AddThings.Models
{
    public class Response
    {
        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("creator")]
        public ResponseCreator Creator { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("metadata")]
        public string Metadata { get; set; }

        [JsonProperty("owner")]
        public ResponseOwner Owner { get; set; }

        [JsonProperty("personId")]
        public string PersonId { get; set; }

        [JsonProperty("thingShareUserList")]
        public List<ResponseThingShareUserList> ThingShareUserList { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }

        [JsonProperty("thingShareUserIdentity")]
        public List<ResponseThingShareUserIdentity> ThingShareUserIdentity { get; set; }

        [JsonProperty("childParents")]
        public List<ResponseChildParent> ChildParents { get; set; }

        [JsonProperty("insertTime")]
        public long? InsertTime { get; set; }

        [JsonProperty("insertTimeShamsi")]
        public string InsertTimeShamsi { get; set; }

        [JsonProperty("updateTime")]
        public long? UpdateTime { get; set; }

        [JsonProperty("updateTimeShamsi")]
        public string UpdateTimeShamsi { get; set; }
    }
}