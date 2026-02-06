using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels;

public class ExceptionMessage
{
    [JsonProperty("exceptions")]
    public object Exceptions { get; set; }
}
