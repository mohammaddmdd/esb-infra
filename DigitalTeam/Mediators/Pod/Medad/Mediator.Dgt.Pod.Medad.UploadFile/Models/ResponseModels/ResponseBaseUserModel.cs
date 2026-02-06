using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.UploadFile.Models.ResponseModels;

public abstract class ResponseBaseUser
{
    [JsonProperty("username")]
    public string Username { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("roles")]
    public List<string> Roles { get; set; }

    [JsonProperty("ssoId")]
    public long? SsoId { get; set; }
}