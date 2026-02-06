using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models.SubModels;

public class ApiGatewayDataResponse
{
    [JsonProperty("isValid")]
    public bool? IsValid { get; set; }

    [JsonProperty("gamID")]
    public string GamId { get; set; }
}
