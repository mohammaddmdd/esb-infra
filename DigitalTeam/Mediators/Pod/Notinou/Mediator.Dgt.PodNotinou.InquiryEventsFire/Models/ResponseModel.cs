

using Mediator.Dgt.PodNotinou.InquiryEventsFire.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.InquiryEventsFire.Models;

public class Response
{
    [JsonProperty("hasError")]
    public bool? HasError { get; set; }

    [JsonProperty("errorDescription")]
    public string ErrorDescription { get; set; }

    [JsonProperty("errorCode")]
    public long? ErrorCode { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("content")]
    public List<ResponseEventsFire> Content { get; set; }

    [JsonProperty("price")]
    public decimal? Price { get; set; }

    [JsonProperty("status")]
    public long? Status { get; set; }

    [JsonProperty("totalCount")]
    public long? TotalCount { get; set; }

    [JsonProperty("referenceId")]
    public string ReferenceId { get; set; }

    [JsonProperty("trackerId")]
    public string TrackerId { get; set; }
}
