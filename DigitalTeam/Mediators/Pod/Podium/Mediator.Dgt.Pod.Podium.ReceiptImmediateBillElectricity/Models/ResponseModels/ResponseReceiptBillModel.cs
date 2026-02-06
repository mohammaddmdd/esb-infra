

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;

public class ResponseReceiptBill
{
    [JsonProperty("Envelope")]
    public ResponseEnvelope Envelope { get; set; }
}
