using Mediator.Dgt.PodDgt.GetAccountBill.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.GetAccountBill.Models;

public class Response
{
    [JsonProperty("hasError")]
    public bool? HasError { get; set; }

    [JsonProperty("messageId")]
    public long? MessageId { get; set; }

    [JsonProperty("message")]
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
    public List<ResponseAccountBillResult> ResponseAccountBill { get; set; }

    [JsonProperty("aggregations")]
    public ResponseAggregation ResponseAggregation { get; set; }
}
