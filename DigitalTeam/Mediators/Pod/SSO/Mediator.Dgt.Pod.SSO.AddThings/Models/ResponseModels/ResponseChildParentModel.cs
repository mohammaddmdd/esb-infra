using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.AddThings.Models.ResponseModels
{
    public class ResponseChildParent
    {
        [JsonProperty("nationalcode")]
        public string NationalCode { get; set; }

        [JsonProperty("bcocrValid")]
        public bool? BcocrValid { get; set; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }

        [JsonProperty("relationType")]
        public string RelationType { get; set; }

        [JsonProperty("parentInfo")]
        public ResponseParentInfo ParentInfo { get; set; }
    }
}
