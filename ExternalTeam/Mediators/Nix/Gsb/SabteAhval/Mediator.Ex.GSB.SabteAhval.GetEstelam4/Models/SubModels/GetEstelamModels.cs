using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetEstelam4.Models.SubModels;

public class GetEstelam
{
    [JsonProperty("return")]
    public Return Return { get; set; }
}
