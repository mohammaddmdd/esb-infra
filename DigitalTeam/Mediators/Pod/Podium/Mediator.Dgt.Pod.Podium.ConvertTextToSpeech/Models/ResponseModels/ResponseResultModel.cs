using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

public class ResponseResult
{
    [JsonProperty("result")]
    public string Result { get; set; }

    [JsonProperty("statusCode")]
    public string StatusCode { get; set; }
    
}
