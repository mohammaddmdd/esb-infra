using Mediator.Ex.GSB.SabteAsnad.GetLatestInfo.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAsnad.GetLatestInfo.Models;

public class Response
{
    [JsonProperty("result")]
    public ResponseResult Result { get; set; }

    [JsonProperty("status")]
    public Status Status { get; set; }
}   
