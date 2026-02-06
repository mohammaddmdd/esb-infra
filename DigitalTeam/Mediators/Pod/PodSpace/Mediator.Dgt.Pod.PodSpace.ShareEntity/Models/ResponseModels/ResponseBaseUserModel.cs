
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResponseModels;

public class ResponseBaseUser
{
    [JsonProperty("username")]
    public string Username { get; set; }

    [JsonProperty("ssoId")]
    public long? SsoId { get; set; }

    [JsonProperty("type")]
    public string Type { get; set; }
}
