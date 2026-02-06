
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;

public class ResponseInnerResult
{
    [JsonProperty("statusCode")]
    public long? StatusCode { get; set; }

    [JsonProperty("result")]
    public ResponseReceiptBill Result { get; set; }
}
