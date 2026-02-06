
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels;

public class Fault
{
    [JsonProperty("faultcode")]
    public string FaultCode { get; set; }

    [JsonProperty("faultstring")]
    public string FaultString { get; set; }
}
