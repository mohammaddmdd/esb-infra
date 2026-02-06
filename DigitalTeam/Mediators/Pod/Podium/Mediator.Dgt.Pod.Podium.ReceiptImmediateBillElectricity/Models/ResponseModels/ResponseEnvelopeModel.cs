using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;

public class ResponseEnvelope
{
    [JsonProperty("Body")]
    public ResponseBody Body { get; set; }
}