
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.CreateDocument.Models.ResponseModels;

public class ResponseFile
{
    [JsonProperty("base64")]
    public string File { get; set; }
}
