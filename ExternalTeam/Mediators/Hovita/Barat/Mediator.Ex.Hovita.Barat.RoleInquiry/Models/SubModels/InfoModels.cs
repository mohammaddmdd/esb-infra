using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.RoleInquiry.Models.SubModels;

public class Info
{
    [JsonProperty("role")]
    public string Role { get; set; }
}
