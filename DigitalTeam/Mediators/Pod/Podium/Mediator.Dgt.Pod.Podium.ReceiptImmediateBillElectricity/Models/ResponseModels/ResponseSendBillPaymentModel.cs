using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;

public class ResponseSendBillPayment
{
    [JsonProperty("SendBillPaymentResult")]
    public string SendBillPaymentResult { get; set; }
}