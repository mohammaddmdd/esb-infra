

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.GetListKeys.Models.ResponseModels;

public class ResponseShareClient
{
    // شناسه کلاینت
    [JsonProperty("clientId")]
    public string ClientId { get; set; }

    // نام کلاینت
    [JsonProperty("name")]
    public string Name { get; set; }

    // آیکون کلاینت
    [JsonProperty("icon")]
    public string Icon { get; set; }
}
