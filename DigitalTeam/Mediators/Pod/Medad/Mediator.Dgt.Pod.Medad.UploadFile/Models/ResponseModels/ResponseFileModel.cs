

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.UploadFile.Models.ResponseModels;

public class ResponseFile
{
    [JsonProperty("status")]
    public int? Status { get; set; }

    [JsonProperty("path")]
    public string Path { get; set; }

    [JsonProperty("timestamp")]
    public string Timestamp { get; set; }

    [JsonProperty("result")]
    public ResponseUpload Result { get; set; }

    [JsonProperty("reference")]
    public string Reference { get; set; }
}