using Newtonsoft.Json;
using Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models;

public class Response
{
    [JsonProperty("hasError")]
    public bool? HasError { get; set; }

    [JsonProperty("messageId")]
    public long? MessageId { get; set; }

    [JsonProperty("referenceNumber")]
    public string ReferenceNumber { get; set; }

    [JsonProperty("errorCode")]
    public string ErrorCode { get; set; }

    [JsonProperty("count")]
    public int? Count { get; set; }

    [JsonProperty("ott")]
    public string Ott { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("result")]
    public ResponseCartable Result { get; set; }

}
