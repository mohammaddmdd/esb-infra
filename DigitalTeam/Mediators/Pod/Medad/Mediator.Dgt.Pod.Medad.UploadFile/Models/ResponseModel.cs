using Mediator.Dgt.Pod.Medad.UploadFile.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.UploadFile.Models;

public class Response
{
    [JsonProperty("referenceNumber")]
    public string ReferenceNumber { get; set; }

    [JsonProperty("message")]
    public List<string> Message { get; set; }

    [JsonProperty("result")]
    public ResponseUploadFile ResponseResult { get; set; }

    [JsonProperty("error")]
    public string Error { get; set; }

    [JsonProperty("status")]
    public int? Status { get; set; }
}