using Newtonsoft.Json;

namespace Mediator.Pod.NajaInstantApprovalOfBill.Models
{
    public class ResponseModel
    {
        [JsonProperty(PropertyName = "hasError")]
        public bool HasError { get; set; }
        [JsonProperty(PropertyName = "messageId")]
        public int MessageId { get; set; }
        [JsonProperty(PropertyName = "referenceNumber")]
        public string ReferenceNumber { get; set; }
        [JsonProperty(PropertyName = "errorCode")]
        public int ErrorCode { get; set; }
        [JsonProperty(PropertyName = "count")]
        public int Count { get; set; }
        [JsonProperty(PropertyName = "ott")]
        public string Ott { get; set; }
        [JsonProperty(PropertyName = "result")]
        public PodResult Result { get; set; }
        [JsonProperty(PropertyName = "message")]
        public string Message { get; set; }
    }
    public class PodResult
    {
        [JsonProperty(PropertyName = "result")]
        public string Result { get; set; }
        [JsonProperty(PropertyName = "header")]
        public Header Header { get; set; }
        [JsonProperty(PropertyName = "statusCode")]
        public int StatusCode { get; set; }
    }
    public class Header
    {
        [JsonProperty(PropertyName = "Transfer-Encoding")]
        public string TransferEncoding { get; set; }
        public string Server { get; set; }
        public string Connection { get; set; }
        public string Date { get; set; }
        [JsonProperty(PropertyName = "Content-Type")]
        public string ContentType { get; set; }
    }
}
