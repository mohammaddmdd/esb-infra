using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.ResponseModels;

public class ResponseConscriptStatus
{
    [JsonProperty("result")]
    public string Result { get; set; }

    [JsonProperty("description")]
    public string Description { get; set; }

    [JsonProperty("expirationDate")]
    public string ExpirationDate { get; set; }

    [JsonProperty("errorCode")]
    public string ErrorCode { get; set; }

    [JsonProperty("errorMessage")]
    public string Message { get; set; }
}

