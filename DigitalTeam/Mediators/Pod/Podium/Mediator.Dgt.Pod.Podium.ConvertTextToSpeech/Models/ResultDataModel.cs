using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResultModels;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models;

public class ResultData
{
    public string ReferenceNumber { get; set; }

    public ResultInResult Result { get; set; }

    public static ResultData Create(Response data, ResponseInnerResult innerData)
    {
        if (data == null)
            return null;

        return new ResultData
        {
            ReferenceNumber = data.ReferenceNumber,
            Result = ResultInResult.Create(innerData)
        };
    }

}
