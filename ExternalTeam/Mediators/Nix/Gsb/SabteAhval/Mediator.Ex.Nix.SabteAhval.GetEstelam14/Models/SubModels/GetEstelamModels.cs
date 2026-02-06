using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels;

public class GetEstelam
{
    [JsonProperty("return")]
    public Return Return { get; set; }
}
