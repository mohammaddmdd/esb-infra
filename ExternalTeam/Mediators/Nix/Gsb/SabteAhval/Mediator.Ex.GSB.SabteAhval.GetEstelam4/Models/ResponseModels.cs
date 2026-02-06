using Mediator.Ex.GSB.SabteAhval.GetEstelam4.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetEstelam4.Models;

public class Response
{
    [JsonProperty("result")]
    public InquiryResult Result { get; set; }

    [JsonProperty("status")]
    public Status Status { get; set; }
}   
