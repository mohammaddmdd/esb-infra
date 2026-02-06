using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.UploadFile.Models.ResponseModels;

public class ResponseUploadFile
{
    [JsonProperty("data")]
    public ResponseFile Data { get; set; }
}
