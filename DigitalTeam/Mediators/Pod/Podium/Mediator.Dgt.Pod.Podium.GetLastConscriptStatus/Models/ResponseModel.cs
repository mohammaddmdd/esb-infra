using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models;

public class Response
{
    [JsonProperty("hasError")]
    public bool? HasError { get; set; }

    [JsonProperty("messageId")]
    public long? MessageId { get; set; }

    [JsonProperty("Message")]
    public string Message { get; set; }

    [JsonProperty("referenceNumber")]
    public string ReferenceNumber { get; set; }

    [JsonProperty("errorCode")]
    public string ErrorCode { get; set; }

    [JsonProperty("count")]
    public int? Count { get; set; }

    [JsonProperty("ott")]
    public string Ott { get; set; }

    [JsonProperty("result")]
    public string Result { get; set; }

    [JsonProperty("httpStatusCode")]
    public string HttpStatusCode { get; set; }      
}

