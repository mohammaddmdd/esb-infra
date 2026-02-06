using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Models.SubModels;

public class ResultResponse
{
    [JsonProperty("data")]
    public DataResponse Data { get; set; }

    [JsonProperty("status")]
    public Status Status { get; set; }
}
