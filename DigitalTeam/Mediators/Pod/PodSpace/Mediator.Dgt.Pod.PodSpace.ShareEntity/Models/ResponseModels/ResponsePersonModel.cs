

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResponseModels;

public class ResponsePerson : ResponseBaseUser
{
    [JsonProperty("avatar")]
    public string Avatar { get; set; }
}
