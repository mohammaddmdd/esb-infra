using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models.ResponseModels;

public class ResponseRequester : ResponseBaseUser
{
    [JsonProperty("profileImage")]
    public string ProfileImage { get; set; }
}
