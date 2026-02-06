

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models.ResponseModels;

public class ResponseBaseUser
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("ssoId")]
    public string SsoId { get; set; }

    [JsonProperty("ssoIssuerCode")]
    public long? SsoIssuerCode { get; set; }
}
