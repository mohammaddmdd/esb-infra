using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResultModels;

public class ResultEnvelope
{
    public ResultBody Body { get; set; }

    public static ResultEnvelope Create(ResponseEnvelope data)
    {
        if (data == null)
            return null;

        return new ResultEnvelope
        {
            Body = ResultBody.Create(data.Body)
        };

    }
}