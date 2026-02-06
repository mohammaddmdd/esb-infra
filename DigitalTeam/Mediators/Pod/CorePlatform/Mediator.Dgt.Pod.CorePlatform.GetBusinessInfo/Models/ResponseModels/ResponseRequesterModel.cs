using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels
{
    public class ResponseRequester : ResponseOwner
    {
        [JsonProperty("profileImage")]
        public string ProfileImage { get; set; }
    }
}
