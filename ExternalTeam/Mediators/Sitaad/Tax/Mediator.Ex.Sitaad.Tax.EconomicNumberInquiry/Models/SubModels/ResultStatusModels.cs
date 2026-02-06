using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models.SubModels;

public class ResultStatusResponse
{
    [JsonProperty("statusCode")]
    public long? StatusCode { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }
}
