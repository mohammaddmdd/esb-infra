using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.AddThings.Models.ResponseModels
{
    public class ResponseThingShareUserIdentity
    {
        [JsonProperty("userIdentity")]
        public string UserIdentity { get; set; }

        [JsonProperty("userIdentityType")]
        public string UserIdentityType { get; set; }
    }
}
