
using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResultModels;

public class ResultReceiptBill
{
    public ResultEnvelope Envelope { get; set; }

    public static ResultReceiptBill Create(ResponseReceiptBill data)
    {
        if (data == null)
            return null;

        return new ResultReceiptBill
        {
            Envelope = ResultEnvelope.Create(data.Envelope)
        };
    }
}