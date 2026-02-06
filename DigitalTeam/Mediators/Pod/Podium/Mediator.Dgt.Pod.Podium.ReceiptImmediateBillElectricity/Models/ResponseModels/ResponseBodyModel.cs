using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;

public class ResponseBody
{
    [JsonProperty("SendBillPaymentResponse")]
    public ResponseSendBillPayment SendBillPaymentResponse { get; set; }
}