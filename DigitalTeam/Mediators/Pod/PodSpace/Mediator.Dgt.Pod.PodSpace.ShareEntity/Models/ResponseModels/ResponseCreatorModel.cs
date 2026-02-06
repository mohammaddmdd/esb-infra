

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResponseModels;

public class ResponseCreator : ResponseBaseUser
{
    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("roles")]
    public List<string> Roles { get; set; }
}
