using Mediator.Dgt.Pod.Medad.CreateDocument.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.CreateDocument.Models;

public class Response
{
    [JsonProperty("code")]
    public long? Code { get; set; }

    [JsonProperty("error")]
    public List<ResponseErrorModel> Error { get; set; }

    [JsonProperty("status")]
    public string Status { get; set; }

    [JsonProperty("referenceNumber")]
    public string ReferenceNumber { get; set; }
    
    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("data")]
    public ResponseFile ResponseData { get; set; }
}
