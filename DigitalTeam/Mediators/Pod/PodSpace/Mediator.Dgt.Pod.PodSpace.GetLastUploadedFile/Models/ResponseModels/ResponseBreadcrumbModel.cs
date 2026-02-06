

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels;

public class ResponseBreadcrumb
{
    [JsonProperty("hash")]
    public string Hash { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("attributes")]
    public List<string> Attributes { get; set; }
}
