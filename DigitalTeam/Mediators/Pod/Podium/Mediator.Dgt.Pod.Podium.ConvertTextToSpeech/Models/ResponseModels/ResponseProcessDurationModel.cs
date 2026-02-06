using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

public class ResponseProcessDetail
{
    [JsonProperty("step")]
    public string Step { get; set; }

    [JsonProperty("durationMs")]
    public long? DurationMs { get; set; }
}
