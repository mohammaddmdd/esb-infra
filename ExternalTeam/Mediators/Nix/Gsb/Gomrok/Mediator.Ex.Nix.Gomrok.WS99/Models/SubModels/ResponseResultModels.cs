using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS99.Models.SubModels;

public class ResponseResult
{
    [JsonProperty("data")]
    public MainData Data { get; set; }

    [JsonProperty("status")]
    public Status Status { get; set; }
}
