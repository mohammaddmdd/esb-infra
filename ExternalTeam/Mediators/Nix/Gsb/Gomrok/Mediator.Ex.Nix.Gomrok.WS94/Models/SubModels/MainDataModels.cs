using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS94.Models.SubModels;

public class MainData
{
    /// <summary>
    /// متن خطا 
    /// </summary>
    [JsonProperty("errorMessage")]
    public string ErrorMessage { get; set; }

    /// <summary>
    /// کد خطا
    /// </summary>
    [JsonProperty("errorCode")]
    public long? ErrorCode { get; set; }

    [JsonProperty("data")]
    public InnerData Data { get; set; }
}
