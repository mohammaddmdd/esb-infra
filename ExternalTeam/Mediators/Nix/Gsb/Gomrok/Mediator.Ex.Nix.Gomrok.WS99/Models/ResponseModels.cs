using Mediator.Ex.Nix.Gomrok.WS99.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS99.Models;

public class Response
{
    [JsonProperty("result")]
    public ResponseResult Result { get; set; }

    [JsonProperty("status")]
    public Status Status { get; set; }

    [JsonProperty("warnings")]
    public string Warnings { get; set; }
}
