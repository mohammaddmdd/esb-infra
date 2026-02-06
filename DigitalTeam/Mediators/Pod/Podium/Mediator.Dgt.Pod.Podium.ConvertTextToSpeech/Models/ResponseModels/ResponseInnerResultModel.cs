using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

public class ResponseInnerResult
{
    [JsonProperty("error")]
    public bool? Error { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    [JsonProperty("requestID")]
    public string RequestId { get; set; }

    [JsonProperty("wordCount")]
    public long? WordCount { get; set; }

    [JsonProperty("customer")]
    public ResponseCustomer Customer { get; set; }

    [JsonProperty("podSpace")]
    public ResponsePodSpace PodSpace { get; set; }

    [JsonProperty("invoice")]
    public ResponseInvoice Invoice { get; set; }


    [JsonProperty("date")]
    public DateTime? Date { get; set; }


    [JsonProperty("processDetail")]
    public List<ResponseProcessDetail> ProcessDetail { get; set; }

}
