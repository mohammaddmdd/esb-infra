using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models.SubModels;

public class ResultEntityResponse
{
    [JsonProperty("data")]
    public DataResponse Data { get; set; }

    [JsonProperty("status")]
    public ResultStatusResponse Status { get; set; }
}
