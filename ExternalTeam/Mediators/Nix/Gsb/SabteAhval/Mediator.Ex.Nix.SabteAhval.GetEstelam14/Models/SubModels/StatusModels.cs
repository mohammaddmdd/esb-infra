using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels;

public class Status
{
    [JsonProperty("statusCode")]
    public long? StatusCode { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }
}
