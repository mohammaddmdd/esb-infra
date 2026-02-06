

using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResultModels;

public class ResultSendBillPayment
{
    public string SendBillPaymentResult { get; set; }

    public static ResultSendBillPayment Create(ResponseSendBillPayment data)
    {
        if (data == null)
            return null;

        return new ResultSendBillPayment
        {
            SendBillPaymentResult = data.SendBillPaymentResult
        };
    }
}