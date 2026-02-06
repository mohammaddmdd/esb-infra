using Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models;

public class Response
{
    [JsonProperty("result")]
    public InquiryResult Result { get; set; }

    [JsonProperty("status")]
    public Status Status { get; set; }
}   
