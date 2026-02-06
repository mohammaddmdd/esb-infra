

using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResultModels;

public class ResultBody
{
    public ResultSendBillPayment SendBillPaymentResponse { get; set; }

    public static ResultBody Create(ResponseBody data)
    {
        if (data == null)
            return null;

        return new ResultBody
        {
            SendBillPaymentResponse = ResultSendBillPayment.Create(data.SendBillPaymentResponse)
        };
    }
}