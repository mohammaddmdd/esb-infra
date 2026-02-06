using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

public class ResponsePodSpace
{
    [JsonProperty("hash")]
    public string Hash { get; set; }

    [JsonProperty("size")]
    public long? Size { get; set; }

    [JsonProperty("extension")]
    public string Extension { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime? UpdateDate { get; set; }

}