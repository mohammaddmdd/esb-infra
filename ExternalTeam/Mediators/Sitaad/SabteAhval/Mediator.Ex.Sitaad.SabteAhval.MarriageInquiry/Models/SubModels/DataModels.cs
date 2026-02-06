using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Models.SubModels;

public class DataResponse
{
    [JsonProperty("status")]
    public string Status { get; set; }

    [JsonProperty("payload")]
    public int? Payload { get; set; }

    [JsonProperty("errors")]
    public string Errors { get; set; }
}
